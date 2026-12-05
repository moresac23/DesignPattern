# Enterprise Design Patterns - Quick Reference Guide

> **Historical archive notice:** This report is retained for reference. Use the [canonical documentation hub](../README.md).

## 🎯 Pattern Selection Matrix

Use this matrix to quickly select the right pattern for your architectural needs:

| Problem | Pattern | Use When | Key Benefit |
|---------|---------|----------|------------|
| Need single instance | **Singleton** | Global access needed | Thread-safe, lazy-loaded |
| Hide object creation | **Factory Method** | Types vary at runtime | Extensible, decoupled |
| Family of related objects | **Abstract Factory** | Themes, variants needed | Consistency across families |
| Complex object construction | **Builder** | Many optional parameters | Readable, validated |
| Expensive object copying | **Prototype** | Need independent clones | Performance, versioning |
| Incompatible interfaces | **Adapter** | Legacy system integration | Seamless integration |
| Control access to object | **Proxy** | Lazy load, cache, security | Performance, control |
| One-to-many notification | **Observer** | Event propagation needed | Loose coupling |
| Encapsulate operations | **Command** | Need undo/redo, queuing | Undo/redo, transactions |

---

## 🔧 Quick Implementation Templates

### Singleton (Recommended Approach)
```csharp
public sealed class AppConfiguration
{
    private static readonly Lazy<AppConfiguration> _instance = 
        new Lazy<AppConfiguration>(() => new AppConfiguration());
    
    public static AppConfiguration Instance => _instance.Value;
    
    private AppConfiguration() { /* Initialize */ }
}

// Usage
var config = AppConfiguration.Instance;
```

### Factory Method
```csharp
public class ServiceFactory
{
    private static readonly Dictionary<string, Func<IService>> _factories = 
        new Dictionary<string, Func<IService>>();
    
    public static void Register(string type, Func<IService> factory) =>
        _factories[type] = factory;
    
    public static IService Create(string type) =>
        _factories[type]();
}

// Usage
ServiceFactory.Register("ServiceA", () => new ServiceA());
var service = ServiceFactory.Create("ServiceA");
```

### Builder
```csharp
public class QueryBuilder
{
    private string _select;
    private string _from;
    private List<string> _where = new List<string>();
    
    public QueryBuilder Select(params string[] cols) { _select = string.Join(",", cols); return this; }
    public QueryBuilder From(string table) { _from = table; return this; }
    public QueryBuilder Where(string condition) { _where.Add(condition); return this; }
    
    public string Build() => $"SELECT {_select} FROM {_from}" + 
        (_where.Count > 0 ? $" WHERE {string.Join(" AND ", _where)}" : "");
}

// Usage
var sql = new QueryBuilder()
    .Select("id", "name")
    .From("users")
    .Where("active = 1")
    .Build();
```

### Observer Pattern
```csharp
public interface IObserver<T> where T : EventArgs
{
    void Update(T eventData);
}

public class Observable<T> where T : EventArgs
{
    private List<IObserver<T>> _observers = new List<IObserver<T>>();
    
    public void Subscribe(IObserver<T> observer) => _observers.Add(observer);
    public void Unsubscribe(IObserver<T> observer) => _observers.Remove(observer);
    public void Notify(T eventData) => _observers.ForEach(o => o.Update(eventData));
}

// Usage
var observable = new Observable<DataChangedEventArgs>();
observable.Subscribe(new LoggingObserver());
observable.Notify(new DataChangedEventArgs { Data = "..." });
```

### Command Pattern
```csharp
public interface ICommand { void Execute(); void Undo(); }

public class CommandInvoker
{
    private Stack<ICommand> _history = new Stack<ICommand>();
    
    public void Execute(ICommand cmd) { cmd.Execute(); _history.Push(cmd); }
    public void Undo() { var cmd = _history.Pop(); cmd.Undo(); }
}

// Usage
var invoker = new CommandInvoker();
invoker.Execute(new DeleteCommand(item));
invoker.Undo(); // Reverses deletion
```

---

## 📊 Performance Considerations

### Singleton Creation
| Method | Thread-Safe | Performance | Recommended |
|--------|------------|-------------|-------------|
| Double-checked lock | ✅ Yes | ⭐⭐ (lock overhead) | Compatibility |
| Lazy<T> | ✅ Yes | ⭐⭐⭐⭐ (lock-free after) | **Most cases** |
| Static constructor | ✅ Yes | ⭐⭐⭐⭐⭐ (no locks) | **When possible** |

### Memory Usage
- **Factory Pattern**: Minimal overhead (just registration)
- **Proxy Pattern**: Small overhead per proxy instance
- **Observer Pattern**: Memory = O(n observers)
- **Builder Pattern**: Temporary during construction
- **Prototype Pattern**: Memory = original object size × clones

### Thread Safety
- ✅ Singleton: Built-in thread safety
- ✅ Factory: Thread-safe with ConcurrentDictionary
- ✅ Proxy: Thread-safe by design
- ✅ Observer: Requires lock management
- ✅ Command: Thread-safe with lock on stack

---

## 🔐 Security Checklist

Before deploying patterns in production:

### Input Validation
- ✅ Check null/empty strings
- ✅ Validate numeric ranges
- ✅ Verify object states
- ✅ Check permission levels

### Resource Management
- ✅ Implement IDisposable
- ✅ Use `using` statements
- ✅ Clean up on errors
- ✅ Track resource leaks

### Sensitive Data
- ✅ Mask passwords in logs
- ✅ Don't expose connection strings
- ✅ Encrypt configuration
- ✅ Audit access to sensitive operations

### Error Handling
- ✅ Catch expected exceptions
- ✅ Log error details
- ✅ Don't expose stack traces to users
- ✅ Implement retry logic where appropriate

---

## 🧪 Testing Strategies

### Unit Testing Patterns

```csharp
// Mock interfaces
var mockObserver = new Mock<IObserver<DataEvent>>();
observable.Subscribe(mockObserver.Object);
observable.Notify(new DataEvent());
mockObserver.Verify(x => x.Update(It.IsAny<DataEvent>()));

// Verify command history
var invoker = new CommandInvoker();
invoker.Execute(new TestCommand());
Assert.True(invoker.CanUndo());

// Check singleton instance
var instance1 = AppConfiguration.Instance;
var instance2 = AppConfiguration.Instance;
Assert.Same(instance1, instance2);
```

### Load Testing
```csharp
// Parallel singleton access
Parallel.For(0, 1000, i => {
    var instance = AppConfiguration.Instance;
    Assert.NotNull(instance);
});

// Observer stress test
for (int i = 0; i < 10000; i++)
    observable.Notify(new DataEvent());
```

---

## 📈 Scaling Considerations

### High-Concurrency Scenarios
- Use **Lazy<T>** Singleton for thread-safe initialization
- Use **ConcurrentDictionary** in factories
- Implement **Observer** with thread-safe lists
- Add **Proxy** caching for expensive operations

### Distributed Systems
- Singleton: Per instance (not global)
- Factory: Register in central registry
- Observer: Consider message queues
- Command: Consider persistent command logs

### Microservices
- Factory: Service locator pattern
- Proxy: Remote proxy for service calls
- Observer: Event sourcing/pub-sub
- Command: Command bus pattern

---

## 🎬 Real-World Examples

### E-Commerce Application
```csharp
// Configuration singleton
var config = AppConfiguration.Instance;

// Order service factory
var orderService = ServiceFactory.Create("OrderService");

// Builder for complex queries
var orders = new QueryBuilder()
    .Select("id", "total", "status")
    .From("orders")
    .Where("customer_id = @id")
    .Where("status = 'pending'")
    .Build();

// Observer for inventory updates
inventoryService.Subscribe(new OrderNotifier());
inventoryService.Subscribe(new AnalyticsObserver());

// Command for payment processing with undo
var paymentCommand = new PaymentCommand(order);
commandInvoker.Execute(paymentCommand);
```

### Analytics Dashboard
```csharp
// Singleton for metrics
var metrics = MetricsCollector.Instance;

// Factory for different data sources
var dataSource = DataSourceFactory.Create("database");

// Observer pattern for real-time updates
var dashboard = new Dashboard();
dataProvider.Subscribe(dashboard);

// Proxy for caching expensive queries
var cachedQuery = new QueryProxy(expensiveQuery);
var results = cachedQuery.Execute(); // Fast!
```

### Document Processing
```csharp
// Builder for complex documents
var document = new DocumentBuilder()
    .WithTitle("Report")
    .WithChapters(chapters)
    .WithTOC(true)
    .WithIndex(true)
    .Build();

// Prototype for templates
var template = DocumentPrototype.Instance;
var newDoc = template.DeepClone();

// Command for undo/redo editing
editor.Execute(new EditCommand(document, changes));
editor.Undo(); // Revert changes
```

---

## 🚀 Performance Optimization Tips

### Singleton
```csharp
// ✅ GOOD - Zero-overhead after initialization
private static readonly Lazy<Service> _instance = 
    new Lazy<Service>(() => new Service());

// ❌ AVOID - Lock on every access
private static Service _instance;
private static readonly object _lock = new object();
public static Service Instance
{
    get
    {
        lock (_lock) { /* ... */ } // Lock EVERY TIME
    }
}
```

### Factory
```csharp
// ✅ GOOD - Cache created instances
private static readonly Dictionary<string, IService> _cache = 
    new Dictionary<string, IService>();

// ❌ AVOID - Create new instance every time
public static IService Create(string type) =>
    Activator.CreateInstance(Type.GetType(type)) as IService;
```

### Proxy (Caching)
```csharp
// ✅ GOOD - Cache with TTL
var proxy = new CachingProxy<T>(TimeSpan.FromMinutes(5));

// ✅ GOOD - Invalidate on change
cache.Set(key, value);
// ... later
cache.Invalidate(key);
```

---

## 🔍 Debugging Patterns

### Enable Logging
```csharp
// Add to each pattern
Console.WriteLine($"[{GetType().Name}] Operation: {operationName}");

// With timestamps
Console.WriteLine($"[{DateTime.UtcNow:O}] Event triggered");
```

### Performance Profiling
```csharp
var stopwatch = Stopwatch.StartNew();
// Operation here
stopwatch.Stop();
Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds}ms");
```

### State Verification
```csharp
// Verify singleton uniqueness
var s1 = Singleton.Instance;
var s2 = Singleton.Instance;
Debug.Assert(ReferenceEquals(s1, s2), "Not same instance!");

// Verify observer count
Debug.Assert(observable.ObserverCount > 0, "No observers!");
```

---

## 📋 Migration Checklist

When upgrading from basic to enterprise patterns:

- ✅ Code review of new implementation
- ✅ Unit tests written and passing
- ✅ Integration tests completed
- ✅ Performance benchmarks acceptable
- ✅ Security audit passed
- ✅ Documentation updated
- ✅ Team training completed
- ✅ Rollback plan in place
- ✅ Monitoring configured
- ✅ Deployment approved

---

## 📚 Additional Resources

### Microsoft Docs
- https://docs.microsoft.com/en-us/dotnet/api/system.lazy-1
- https://docs.microsoft.com/en-us/archive/msdn-magazine/2012/june/async-await

### Design Pattern Books
- Gang of Four: "Design Patterns"
- Robert C. Martin: "Clean Code"
- Martin Fowler: "Enterprise Application Architecture Patterns"

### Code Examples
- See `/DesignPattern/` directory for complete implementations
- Run `ConsoleTestDesignPattern` for live demonstrations

---

## 🎓 Training Recommendations

### Level 1: Basics (2-4 hours)
- [ ] Understand what each pattern solves
- [ ] Know when to use each pattern
- [ ] Review basic implementations
- [ ] Run console demos

### Level 2: Implementation (8-12 hours)
- [ ] Implement each pattern
- [ ] Write unit tests
- [ ] Performance profiling
- [ ] Code reviews

### Level 3: Advanced (16-24 hours)
- [ ] Pattern combinations
- [ ] Distributed systems
- [ ] Performance optimization
- [ ] Custom implementations

---

## ✅ Success Criteria

Your patterns are enterprise-ready when:

- ✅ All input validated
- ✅ All errors handled
- ✅ Performance acceptable
- ✅ Security audit passed
- ✅ Thread-safe (where needed)
- ✅ Resource leaks prevented
- ✅ Logging comprehensive
- ✅ Unit tests > 90% coverage
- ✅ Documentation complete
- ✅ Team trained

---

**Happy architecting! 🏗️**
