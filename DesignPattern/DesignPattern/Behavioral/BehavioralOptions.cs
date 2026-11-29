namespace DesignPattern.Behavioral;

public interface IAsyncStrategy<TInput, TResult>
{
    Task<TResult> ExecuteAsync(TInput input, CancellationToken cancellationToken = default);
}

public sealed class TransformStrategy : IAsyncStrategy<string, string>
{
    public Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(input.ToUpperInvariant());
    }
}

public sealed class ReversedStrategy : IAsyncStrategy<string, string>
{
    public Task<string> ExecuteAsync(string input, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new string(input.Reverse().ToArray()));
    }
}

public sealed class StrategyContext<TInput, TResult>
{
    private IAsyncStrategy<TInput, TResult> _strategy;

    public StrategyContext(IAsyncStrategy<TInput, TResult> strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IAsyncStrategy<TInput, TResult> strategy)
    {
        _strategy = strategy;
    }

    public Task<TResult> ExecuteAsync(TInput input, CancellationToken cancellationToken = default) =>
        _strategy.ExecuteAsync(input, cancellationToken);
}

public interface IUndoableCommand
{
    void Execute();
    void Undo();
}

public sealed class CommandHistory
{
    private readonly Stack<IUndoableCommand> _executed = new();

    public void Execute(IUndoableCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        command.Execute();
        _executed.Push(command);
    }

    public bool Undo()
    {
        if (_executed.TryPop(out var command))
        {
            command.Undo();
            return true;
        }

        return false;
    }
}

public sealed class SetValueCommand : IUndoableCommand
{
    private readonly Action<string?> _set;
    private readonly Func<string?> _get;
    private readonly string _next;
    private string? _previous;

    public SetValueCommand(Action<string?> set, Func<string?> get, string next)
    {
        _set = set;
        _get = get;
        _next = next;
    }

    public void Execute()
    {
        _previous = _get();
        _set(_next);
    }

    public void Undo() => _set(_previous);
}

public sealed class AsyncObserver<T>
{
    private readonly List<Func<T, CancellationToken, Task>> _handlers = new();

    public IDisposable Subscribe(Func<T, CancellationToken, Task> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        _handlers.Add(handler);
        return new Subscription(() => _handlers.Remove(handler));
    }

    public async Task PublishAsync(T value, CancellationToken cancellationToken = default)
    {
        foreach (var handler in _handlers.ToArray())
        {
            cancellationToken.ThrowIfCancellationRequested();
            await handler(value, cancellationToken);
        }
    }

    private sealed class Subscription : IDisposable
    {
        private readonly Action _unsubscribe;

        public Subscription(Action unsubscribe) => _unsubscribe = unsubscribe;

        public void Dispose() => _unsubscribe();
    }
}
