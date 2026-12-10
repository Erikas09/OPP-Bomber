using BenchmarkDotNet.Attributes;
using Bomber.Client.Interfaces;
using Bomber.Client.Models;
using Bomber.Client.Network;

namespace Bomber.ProxyBenchmarks;

[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 8)]
public class ProxyBenchmark
{
    private const int RequestCount = 100;

    private IGameServerConnection _connection = null!;
    private GameServerConnectionProxy _proxy = null!;

    [Params(false, true)]
    public bool ChangingInput { get; set; }

    [GlobalSetup]
    public async Task Setup()
    {
        _connection = new GameServerConnection("https://localhost:7064");
        _proxy = new GameServerConnectionProxy(_connection);

        TaskCompletionSource<Guid> assigned = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Action<Guid> onPlayerAssigned = id => assigned.TrySetResult(id);
        _connection.PlayerAssigned += onPlayerAssigned;

        try
        {
            await _connection.ConnectAsync();
            await assigned.Task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        catch
        {
            await _connection.DisconnectAsync();
            throw;
        }
        finally
        {
            _connection.PlayerAssigned -= onPlayerAssigned;
        }
    }

    [Benchmark(Baseline = true)]
    public async Task WithoutProxy()
    {
        for (int i = 0; i < RequestCount; i++)
        {
            MoveRequest request = GetRequest(i);
            await _connection.SendMovementAsync(request);
        }
    }

    [Benchmark]
    public async Task WithProxy()
    {
        _proxy.ResetMovementCache();

        for (int i = 0; i < RequestCount; i++)
        {
            MoveRequest request = GetRequest(i);
            await _proxy.SendMovementAsync(request);
        }
    }

    private MoveRequest GetRequest(int index)
    {
        return new MoveRequest(ChangingInput && index % 2 == 0, false, false, false);
    }

    [GlobalCleanup]
    public async Task Cleanup()
    {
        await _connection.DisconnectAsync();
    }
}
