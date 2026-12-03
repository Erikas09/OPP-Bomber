using Bomber.Domain.Common;
using Bomber.Domain.Common.Interfaces;
using Bomber.Domain.Enums;
using Bomber.Domain.Factories;
using Bomber.Domain.Maps.TileTypes;
using Bomber.Domain.PowerUps;

namespace Bomber.Domain.Maps;

public sealed class Map
{
    public enum MapType
    {
        Classic,
        Ice
    }

    private const int TileSize = 40;
    // Flyweight client: each MapTile (context) holds its own position/id
    // and points to a shared TileType flyweight.
    private readonly MapTile[,] _tiles;
    private MapTile[,]? _initialTiles;
    private readonly List<SpawnPoint> _spawnPoints = [];


    public Guid Id { get; }
    public string Name { get; }
    public int Width { get; }
    public int Height { get; }

    public List<SpawnPoint> SpawnPoints => _spawnPoints;

    public Map(
        Guid id,
        string name,
        int width,
        int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Id = id;
        Name = name;
        Width = width;
        Height = height;

        _tiles = new MapTile[width, height];


    }

    public void CaptureInitialLayout()
    {
        _initialTiles = (MapTile[,])_tiles.Clone();
    }

    public void Reset()
    {
        if (_initialTiles is null)
            throw new InvalidOperationException("Initial map layout was not captured.");

        Array.Copy(_initialTiles, _tiles, _tiles.Length);
    }

    public TileType GetTileType(
        GridPosition position)
    {
        if (!IsInsideMap(position))
            throw new ArgumentOutOfRangeException(nameof(position));

        return _tiles[position.X, position.Y].Type;
    }

    public MapTile GetTile(
        GridPosition position)
    {
        if (!IsInsideMap(position))
            throw new ArgumentOutOfRangeException(nameof(position));

        return _tiles[position.X, position.Y];
    }

    public GridPosition FindPosition(TileType cell)
    {
        IIterator<MapTile> iterator = CreateMapTileIterator();

        while (iterator.HasNext())
        {
            MapTile tile = iterator.Next();
            if (tile.Type == cell)
                return tile.Position;
        }

        return new(-1, -1);
    }

    public void SetTileType(GridPosition position, TileType cell)
    {
        if (!IsInsideMap(position))
            throw new ArgumentOutOfRangeException(nameof(position));

        _tiles[position.X, position.Y] = new MapTile(position, cell);
    }

    public void SetTileType(int x, int y, TileType cell)
    {
        SetTileType(new GridPosition(x, y), cell);
    }

    public IIterator<MapTile> CreateMapTileIterator()
    {
        return new MapTileIterator(this);
    }

    public List<GridPosition> GetAllWalkablePositions()
    {
        List<GridPosition> positions = new();

        IIterator<MapTile> iterator = CreateMapTileIterator();

        while (iterator.HasNext())
        {
            MapTile tile = iterator.Next();

            if (tile.IsWalkable)
                positions.Add(tile.Position);
        }

        return positions;
    }

    public bool IsWalkable(
        GridPosition position)
    {
        if (!IsInsideMap(position))
            return false;

        return _tiles[position.X, position.Y].IsWalkable;
    }

    public bool IsWalkable(Position position, float size)
    {
        int left =
            (int)(position.X / TileSize);

        int right =
            (int)((position.X + size - 1) / TileSize);

        int top =
            (int)(position.Y / TileSize);

        int bottom =
            (int)((position.Y + size - 1) / TileSize);

        GridPosition topLeft =
            new(left, top);

        GridPosition topRight =
            new(right, top);

        GridPosition bottomLeft =
            new(left, bottom);

        GridPosition bottomRight =
            new(right, bottom);

        return IsWalkable(topLeft)
            && IsWalkable(topRight)
            && IsWalkable(bottomLeft)
            && IsWalkable(bottomRight);
    }

    public bool IsInsideMap(
        GridPosition position)
    {
        return IsInsideMap(position.X, position.Y);
    }

    public bool IsInsideMap(
        int x,
        int y)
    {
        return x >= 0 &&
               y >= 0 &&
               x < Width &&
               y < Height;
    }

    public void AddSpawnPoint(
        SpawnPoint spawnPoint)
    {
        if (!IsInsideMap(spawnPoint.Position))
            throw new ArgumentException("Spawn point must be inside the map.", nameof(spawnPoint));

        _spawnPoints.Add(spawnPoint);
    }

    public SpawnPoint? GetSpawnPoint(
        int playerIndex)
    {
        foreach (SpawnPoint spawnPoint in _spawnPoints)
            if (spawnPoint.PlayerIndex == playerIndex)
                return spawnPoint;

        return null;
    }

    public List<SpawnPoint> GetNewSpawnPoints(int playerCount, int count)
    {
        List<SpawnPoint> points = new();

        for (int i = 0; i < count; i++)
        {
            if (_spawnPoints.Count > playerCount + i)
                points.Add(_spawnPoints[playerCount + i]);
        }

        return points;
    }

    public GridPosition GetRandomValidPosition()
    {
        while (true)
        {
            int x = Random.Shared.Next(Width);
            int y = Random.Shared.Next(Height);

            GridPosition position = new GridPosition(x, y);

            if (!IsWalkable(position))
                continue;

            if (_tiles[x, y].Type is not Floor)
                continue;

            return position;
        }
    }

    public void DestroyWall(GridPosition position)
    {
        if (!IsInsideMap(position))
            return;

        TileType cell = GetTileType(position);

        if (cell is IDestructible destructible)
            destructible.Destroy(this);
    }

    public static GridPosition WorldToGridPosition(Position position, float size)
    {
        float centerX = position.X + size / 2f;
        float centerY = position.Y + size / 2f;

        int gridX = (int)(centerX / TileSize);
        int gridY = (int)(centerY / TileSize);

        return new GridPosition(gridX, gridY);
    }

    public static Position GridToWorldPosition(GridPosition position, float size)
    {
        return new(
            (position.X + 0.5f) * TileSize - size * 0.5f,
            (position.Y + 0.5f) * TileSize - size * 0.5f);
    }

    public static Map CreateTestMap(MapType type)
    {
        Map map = new(
            Guid.NewGuid(),
            "Test Map",
            15,
            13);

        IMapFactory factory;

        if (type == MapType.Classic)
            factory = new ClassicMapFactory();
        else
            factory = new IceMapFactory();


        for (int x = 0; x < map.Width; x++)
            for (int y = 0; y < map.Height; y++)
                map.SetTileType(x, y, factory.CreateFloor());

        for (int x = 0; x < map.Width; x++)
        {
            map.SetTileType(x, 0, factory.CreateIndestructibleWall());
            map.SetTileType(x, map.Height - 1, factory.CreateIndestructibleWall());
        }

        for (int y = 0; y < map.Height; y++)
        {
            map.SetTileType(0, y, factory.CreateIndestructibleWall());
            map.SetTileType(map.Width - 1, y, factory.CreateIndestructibleWall());
        }

        for (int x = 2; x < map.Width - 1; x += 2)
            for (int y = 2; y < map.Height - 1; y += 2)
                map.SetTileType(x, y, factory.CreateIndestructibleWall());

        map.SetTileType(3, 1, factory.CreateDestructibleWall());
        map.SetTileType(4, 1, factory.CreateDestructibleWall());
        map.SetTileType(5, 3, factory.CreateDestructibleWall());
        map.SetTileType(7, 5, factory.CreateDestructibleWall());
        map.SetTileType(9, 7, factory.CreateDestructibleWall());

        CreateWallSource(map, factory);

        map.AddSpawnPoint(
            new SpawnPoint(
                Guid.NewGuid(),
                new GridPosition(1, 1),
                0));

        map.AddSpawnPoint(
            new SpawnPoint(
                Guid.NewGuid(),
                new GridPosition(
                    map.Width - 2,
                    1),
                1));

        map.AddSpawnPoint(
            new SpawnPoint(
                Guid.NewGuid(),
                new GridPosition(
                    1,
                    map.Height - 2),
                2));

        map.AddSpawnPoint(
            new SpawnPoint(
                Guid.NewGuid(),
                new GridPosition(
                    map.Width - 2,
                    map.Height - 2),
                3));

        return map;
    }

    static void CreateWallSource(Map map, IMapFactory factory)
    {
        DestructibleWallSource source = factory.CreateDestructibleWallSource();

        map.SetTileType(5, 9, source);

        (int, int)[] positions = [(5, 8), (5, 10), (5, 11)];

        foreach(var pos in positions)
        {
            DestructibleWall wall = factory.CreateDestructibleWall();
            map.SetTileType(pos.Item1, pos.Item2, wall);
            source.AddWall(wall);
        }
    }
}