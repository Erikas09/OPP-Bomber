namespace Bomber.Domain.Maps.TileTypes;

/// <summary>
/// Flyweight Factory. Keeps a pool (cache) of shared <see cref="TileType"/> instances,
/// one per concrete tile type. If the requested flyweight already exists it is returned,
/// otherwise it is created, cached and returned.
/// </summary>
public static class TileTypeFactory
{
    private static readonly Dictionary<Type, TileType> _cache = new();
    private static readonly object _lock = new();

    public static T Get<T>() where T : TileType, new()
    {
        lock (_lock)
        {
            if (typeof(T).GetInterfaces().Contains(typeof(IDestructible)))
                return new T();

            if (!_cache.TryGetValue(typeof(T), out TileType? type))
            {
                type = new T();
                _cache[typeof(T)] = type;
            }

            return (T)type;
        }
    }

    public static int CachedCount
    {
        get
        {
            lock (_lock)
                return _cache.Count;
        }
    }
}
