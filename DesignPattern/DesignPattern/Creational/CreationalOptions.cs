using System.Collections.Concurrent;

namespace DesignPattern.Creational;

public interface IResettable
{
    void Reset();
}

public sealed class ConcurrentObjectPool<T> : IDisposable where T : class, IResettable
{
    private readonly ConcurrentBag<T> _items = new();
    private readonly Func<T> _factory;
    private readonly int _maximumRetained;
    private bool _disposed;

    public ConcurrentObjectPool(Func<T> factory, int maximumRetained = 100)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _maximumRetained = maximumRetained > 0
            ? maximumRetained
            : throw new ArgumentOutOfRangeException(nameof(maximumRetained));
    }

    public T Rent()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return _items.TryTake(out var item) ? item : _factory();
    }

    public void Return(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ObjectDisposedException.ThrowIf(_disposed, this);

        item.Reset();
        if (_items.Count < _maximumRetained)
            _items.Add(item);
    }

    public void Dispose()
    {
        _disposed = true;
        _items.Clear();
    }
}

public sealed class QueryOptions
{
    public string? Table { get; init; }
    public IReadOnlyCollection<string> Columns { get; init; } = Array.Empty<string>();
    public IReadOnlyDictionary<string, object> Filters { get; init; } =
        new Dictionary<string, object>();
    public string? OrderBy { get; init; }
    public int? Take { get; init; }
}
