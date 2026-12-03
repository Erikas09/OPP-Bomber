using System.Diagnostics;
using System.Runtime.CompilerServices;
using Bomber.Domain.Maps;
using Bomber.Domain.Maps.TileTypes;

// Flyweight benchmark: builds the same map layout twice -
//   1) WITH Flyweight:    every tile points to a shared TileType from TileTypeFactory
//   2) WITHOUT Flyweight: every tile gets its own new TileType object
// and measures memory (allocated + live after GC) and speed (build + scan).
//
// Run: dotnet run -c Release --project Benchmarks/Bomber.Benchmarks

const int Repetitions = 5;
const int ScanPasses = 10;

(int Width, int Height)[] sizes = [(15, 13), (100, 100), (500, 500), (1000, 1000)];

Console.WriteLine("# Flyweight benchmark");
Console.WriteLine();
Console.WriteLine($"Runtime: {Environment.Version}, {Environment.ProcessorCount} CPU, Release={IsRelease()}");
Console.WriteLine($"Each value is the average of {Repetitions} runs (after 1 warm-up run). Scan = {ScanPasses} passes reading tile.Type.IsWalkable.");
Console.WriteLine();
Console.WriteLine("| Map | Tiles | Variant | TileType objects | Allocated (KB) | Live after GC (KB) | Bytes / tile | Build (ms) | Scan (ms) |");
Console.WriteLine("|---|---:|---|---:|---:|---:|---:|---:|---:|");

foreach ((int width, int height) in sizes)
{
    Result with = Measure(width, height, useFlyweight: true);
    Result without = Measure(width, height, useFlyweight: false);

    Print(width, height, "With Flyweight", with);
    Print(width, height, "Without Flyweight", without);

    double savedLive = 100.0 * (without.LiveBytes - with.LiveBytes) / without.LiveBytes;
    double savedAlloc = 100.0 * (without.AllocatedBytes - with.AllocatedBytes) / without.AllocatedBytes;
    Console.WriteLine(
        $"| {width}x{height} | | **Saved** | {without.UniqueTypes - with.UniqueTypes:N0} fewer | {savedAlloc:F1} % | {savedLive:F1} % | | | |");
}

static Result Measure(int width, int height, bool useFlyweight)
{
    BuildMap(width, height, useFlyweight); // warm-up (JIT, factory cache)

    double allocated = 0, live = 0, buildMs = 0, scanMs = 0;
    int uniqueTypes = 0;

    for (int i = 0; i < Repetitions; i++)
    {
        RunOnce(width, height, useFlyweight,
            out long alloc, out long liveDelta, out double build, out double scan, out int unique);

        allocated += alloc;
        live += liveDelta;
        buildMs += build;
        scanMs += scan;
        uniqueTypes = unique;
    }

    return new Result(
        uniqueTypes,
        allocated / Repetitions,
        live / Repetitions,
        buildMs / Repetitions,
        scanMs / Repetitions);
}

// Kept out of line so no reference to a previous map survives on the stack
// and the "live before" snapshot really is empty.
[MethodImpl(MethodImplOptions.NoInlining)]
static void RunOnce(int width, int height, bool useFlyweight,
    out long allocated, out long liveDelta, out double buildMs, out double scanMs, out int uniqueTypes)
{
    ForceGc();
    long liveBefore = GC.GetTotalMemory(forceFullCollection: true);
    long allocBefore = GC.GetAllocatedBytesForCurrentThread();
    Stopwatch sw = Stopwatch.StartNew();

    Map map = BuildMap(width, height, useFlyweight);

    sw.Stop();
    long allocAfter = GC.GetAllocatedBytesForCurrentThread();
    long liveAfter = GC.GetTotalMemory(forceFullCollection: true);

    allocated = allocAfter - allocBefore;
    liveDelta = liveAfter - liveBefore;
    buildMs = sw.Elapsed.TotalMilliseconds;

    sw.Restart();
    int walkable = Scan(map);
    sw.Stop();
    scanMs = sw.Elapsed.TotalMilliseconds;

    uniqueTypes = CountUniqueTypes(map);
    GC.KeepAlive(walkable);
    GC.KeepAlive(map);
}

// Same layout as Map.CreateTestMap, scaled: floor everywhere, border and pillars
// are indestructible walls, ~10 % destructible walls (fixed seed).
static Map BuildMap(int width, int height, bool useFlyweight)
{
    Map map = new(Guid.NewGuid(), "Benchmark", width, height);
    Random random = new(42);

    for (int x = 0; x < width; x++)
    {
        for (int y = 0; y < height; y++)
        {
            bool border = x == 0 || y == 0 || x == width - 1 || y == height - 1;
            bool pillar = x % 2 == 0 && y % 2 == 0;

            TileType type;

            if (border || pillar)
                type = useFlyweight ? TileTypeFactory.Get<ClassicIndestructibleWall>() : new ClassicIndestructibleWall();
            else if (random.NextDouble() < 0.10)
                type = useFlyweight ? TileTypeFactory.Get<ClassicDestructibleWall>() : new ClassicDestructibleWall();
            else
                type = useFlyweight ? TileTypeFactory.Get<ClassicFloor>() : new ClassicFloor();

            map.SetTileType(x, y, type);
        }
    }

    return map;
}

static int Scan(Map map)
{
    int walkable = 0;

    for (int pass = 0; pass < ScanPasses; pass++)
    {
        var iterator = map.CreateMapTileIterator();

        while (iterator.HasNext())
        {
            if (iterator.Next().Type.IsWalkable)
                walkable++;
        }
    }

    return walkable;
}

static int CountUniqueTypes(Map map)
{
    HashSet<TileType> unique = new(ReferenceEqualityComparer.Instance);
    var iterator = map.CreateMapTileIterator();

    while (iterator.HasNext())
        unique.Add(iterator.Next().Type);

    return unique.Count;
}

static void Print(int width, int height, string variant, Result r)
{
    int tiles = width * height;
    Console.WriteLine(
        $"| {width}x{height} | {tiles:N0} | {variant} | {r.UniqueTypes:N0} | {r.AllocatedBytes / 1024:N1} | {r.LiveBytes / 1024:N1} | {r.LiveBytes / tiles:F1} | {r.BuildMs:F3} | {r.ScanMs:F3} |");
}

static void ForceGc()
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
}

static bool IsRelease()
{
#if DEBUG
    return false;
#else
    return true;
#endif
}

record Result(int UniqueTypes, double AllocatedBytes, double LiveBytes, double BuildMs, double ScanMs);
