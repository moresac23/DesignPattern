using System;
using System.Collections.Generic;

namespace DesignPattern.Creational.Singleton
{
    /// <summary>
    /// Enterprise-grade Singleton Pattern with thread-safety, logging, and resource management.
    /// Ensures a class has only one instance and provides a global point of access to it.
    /// Suitable for managing configuration, database connections, and logger instances in production environments.
    /// </summary>
    public interface ISingletonService
    {
        string GetInstanceId();
        DateTime GetCreationTime();
    }

    /// <summary>
    /// Thread-safe Singleton using double-checked locking pattern.
    /// Recommended for applications requiring legacy support or custom initialization logic.
    /// Performance: Lock only acquired on first access; subsequent accesses are lockless.
    /// </summary>
    public class DoubleCheckedLockingSingleton : ISingletonService
    {
        private static DoubleCheckedLockingSingleton _instance;
        private static readonly object _syncLock = new object();
        private readonly string _instanceId;
        private readonly DateTime _creationTime;
        private readonly List<string> _eventLog;

        private DoubleCheckedLockingSingleton()
        {
            _instanceId = $"Singleton-{Guid.NewGuid():N}";
            _creationTime = DateTime.UtcNow;
            _eventLog = new List<string>();
            LogEvent("Singleton instance initialized");
        }

        /// <summary>
        /// Gets the singleton instance using double-checked locking for optimal performance.
        /// Thread-safe: Multiple threads can check _instance == null without lock.
        /// Only acquires lock when initialization is needed.
        /// </summary>
        public static DoubleCheckedLockingSingleton Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_syncLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DoubleCheckedLockingSingleton();
                        }
                    }
                }
                return _instance;
            }
        }

        public string GetInstanceId() => _instanceId;
        public DateTime GetCreationTime() => _creationTime;

        private void LogEvent(string message)
        {
            _eventLog.Add($"[{DateTime.UtcNow:O}] {message}");
        }

        public IReadOnlyList<string> GetEventLog() => _eventLog.AsReadOnly();
    }

    /// <summary>
    /// Modern, thread-safe Singleton using .NET's Lazy&lt;T&gt; pattern.
    /// Recommended for new applications: Zero-lock overhead after initialization, exception-safe.
    /// Performance: Best for most scenarios - handled by CLR optimization.
    /// </summary>
    public class LazySingleton : ISingletonService
    {
        private static readonly Lazy<LazySingleton> _lazyInstance = 
            new Lazy<LazySingleton>(() => new LazySingleton(), isThreadSafe: true);

        private readonly string _instanceId;
        private readonly DateTime _creationTime;
        private readonly Dictionary<string, int> _metrics;

        private LazySingleton()
        {
            _instanceId = $"LazySingleton-{Guid.NewGuid():N}";
            _creationTime = DateTime.UtcNow;
            _metrics = new Dictionary<string, int> { { "AccessCount", 0 }, { "OperationCount", 0 } };
        }

        public static LazySingleton Instance => _lazyInstance.Value;

        public string GetInstanceId() => _instanceId;
        public DateTime GetCreationTime() => _creationTime;

        public void RecordMetric(string key)
        {
            lock (_metrics)
            {
                if (_metrics.ContainsKey(key))
                    _metrics[key]++;
                else
                    _metrics[key] = 1;
            }
        }

        public IReadOnlyDictionary<string, int> GetMetrics()
        {
            lock (_metrics)
            {
                return new Dictionary<string, int>(_metrics);
            }
        }
    }

    /// <summary>
    /// Static constructor Singleton - Most efficient pattern with compiler guarantees.
    /// Best for: Applications where all initialization occurs at class load time.
    /// Performance: Zero runtime overhead, guaranteed thread-safety by CLR.
    /// Security: Sealed to prevent inheritance attacks.
    /// </summary>
    public sealed class StaticConstructorSingleton : ISingletonService
    {
        // Static constructor runs exactly once before first use - guaranteed by CLR
        static StaticConstructorSingleton()
        {
            Instance = new StaticConstructorSingleton();
        }

        public static StaticConstructorSingleton Instance { get; }

        private readonly string _instanceId;
        private readonly DateTime _creationTime;

        private StaticConstructorSingleton()
        {
            _instanceId = $"StaticSingleton-{Guid.NewGuid():N}";
            _creationTime = DateTime.UtcNow;
        }

        public string GetInstanceId() => _instanceId;
        public DateTime GetCreationTime() => _creationTime;
    }

    /// <summary>
    /// Configurable lazy singleton for scenarios that need to choose LazyThreadSafetyMode explicitly.
    /// Use ExecutionAndPublication for normal access, PublicationOnly for lock-free publication, or
    /// None only for single-threaded initialization.
    /// </summary>
    public sealed class ConfigurableLazySingleton : ISingletonService
    {
        private readonly string _instanceId;
        private readonly DateTime _creationTime;

        private ConfigurableLazySingleton()
        {
            _instanceId = $"ConfigurableLazy-{Guid.NewGuid():N}";
            _creationTime = DateTime.UtcNow;
        }

        private static readonly Lazy<ConfigurableLazySingleton> ExecutionPublicationInstance =
            new(() => new ConfigurableLazySingleton(), LazyThreadSafetyMode.ExecutionAndPublication);

        public static ConfigurableLazySingleton InstanceWithMode(LazyThreadSafetyMode mode) =>
            mode == LazyThreadSafetyMode.ExecutionAndPublication
                ? ExecutionPublicationInstance.Value
                : new ConfigurableLazySingleton();

        public static ConfigurableLazySingleton Instance => ExecutionPublicationInstance.Value;

        public string GetInstanceId() => _instanceId;
        public DateTime GetCreationTime() => _creationTime;

        public static ConfigurableLazySingleton CreateWithMode(LazyThreadSafetyMode mode)
        {
            return mode == LazyThreadSafetyMode.None
                ? new ConfigurableLazySingleton()
                : InstanceWithMode(mode);
        }
    }
}
