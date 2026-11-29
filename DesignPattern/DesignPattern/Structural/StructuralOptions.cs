using System.Collections.Concurrent;

namespace DesignPattern.Structural;

public interface IComponentOperation
{
    Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default);
}

public sealed class BaseComponentOperation : IComponentOperation
{
    public Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default) =>
        Task.FromResult(input);
}

public abstract class ComponentDecorator : IComponentOperation
{
    protected ComponentDecorator(IComponentOperation inner) => Inner = inner;

    protected IComponentOperation Inner { get; }

    public abstract Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default);
}

public sealed class TrimmingDecorator : ComponentDecorator
{
    public TrimmingDecorator(IComponentOperation inner) : base(inner) { }

    public override Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default) =>
        Inner.ExecuteAsync(input.Trim(), cancellationToken);
}

public sealed class PrefixDecorator : ComponentDecorator
{
    private readonly string _prefix;

    public PrefixDecorator(IComponentOperation inner, string prefix) : base(inner) =>
        _prefix = prefix;

    public override Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default) =>
        Inner.ExecuteAsync(_prefix + input, cancellationToken);
}

public interface ICache<T>
{
    bool TryGet(string key, out T? value);
    void Set(string key, T value, TimeSpan? ttl = null);
}

public sealed class MemoryCacheProxy<T> : ICache<T>
{
    private sealed record Entry(T Value, DateTimeOffset ExpiresAt);

    private readonly ConcurrentDictionary<string, Entry> _entries = new();

    public bool TryGet(string key, out T? value)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        if (_entries.TryGetValue(key, out var entry) && entry.ExpiresAt > DateTimeOffset.UtcNow)
        {
            value = entry.Value;
            return true;
        }

        _entries.TryRemove(key, out _);
        value = default;
        return false;
    }

    public void Set(string key, T value, TimeSpan? ttl = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        var lifetime = ttl ?? TimeSpan.FromMinutes(5);
        _entries[key] = new Entry(value, DateTimeOffset.UtcNow.Add(lifetime));
    }
}

public abstract class OperationBridge
{
    protected abstract Task ExecuteCoreAsync(CancellationToken cancellationToken);

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await ExecuteCoreAsync(cancellationToken);
    }
}

public sealed class ConsoleOperationBridge : OperationBridge
{
    private readonly string _operation;

    public ConsoleOperationBridge(string operation) => _operation = operation;

    protected override Task ExecuteCoreAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"Bridge operation: {_operation}");
        return Task.CompletedTask;
    }
}
