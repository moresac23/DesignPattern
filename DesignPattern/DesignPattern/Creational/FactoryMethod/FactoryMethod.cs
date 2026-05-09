using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace DesignPattern.Creational.FactoryMethod
{
    /// <summary>
    /// Enterprise-grade Factory Method Pattern with configuration, logging, and resource pooling.
    /// Defines an interface for creating objects while letting implementations decide which class to instantiate.
    /// Enables loose coupling and facilitates testing through dependency injection.
    /// Suitable for: Data access layer, service creation, middleware components, and plugin systems.
    /// </summary>

    /// <summary>
    /// Represents an entity that can be created and disposed.
    /// Enforces resource management and lifecycle concerns in enterprise applications.
    /// </summary>
    public interface ICreatable : IDisposable
    {
        string GetId();
        DateTime GetCreationTime();
        void Execute();
    }

    /// <summary>
    /// Database service factory - Real-world enterprise example.
    /// Demonstrates factory method for creating different database connection types.
    /// </summary>
    public interface IDatabaseService : ICreatable
    {
        string GetConnectionString();
        void Connect();
        void Disconnect();
    }

    public class SqlServerDatabaseService : IDatabaseService
    {
        private readonly string _connectionString;
        private readonly string _serviceId;
        private readonly DateTime _creationTime;
        private bool _isConnected;
        private bool _disposed;

        public SqlServerDatabaseService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

            _connectionString = connectionString;
            _serviceId = $"SqlServer-{Guid.NewGuid():N}";
            _creationTime = DateTime.UtcNow;
            _isConnected = false;
        }

        public string GetId() => _serviceId;
        public DateTime GetCreationTime() => _creationTime;
        public string GetConnectionString() => _connectionString;

        public void Connect()
        {
            ThrowIfDisposed();
            _isConnected = true;
            Console.WriteLine($"[{_serviceId}] Connected to SQL Server: {MaskConnectionString(_connectionString)}");
        }

        public void Disconnect()
        {
            ThrowIfDisposed();
            _isConnected = false;
            Console.WriteLine($"[{_serviceId}] Disconnected from SQL Server");
        }

        public void Execute()
        {
            ThrowIfDisposed();
            if (!_isConnected)
                throw new InvalidOperationException("Cannot execute queries on disconnected database service.");

            Console.WriteLine($"[{_serviceId}] Executing SQL Server query...");
        }

        private string MaskConnectionString(string connectionString)
        {
            // Security: Mask sensitive information
            return connectionString.Length > 20 
                ? connectionString.Substring(0, 20) + "***" 
                : "***";
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(SqlServerDatabaseService));
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                if (_isConnected)
                    Disconnect();
                _disposed = true;
            }
        }
    }

    public class MySqlDatabaseService : IDatabaseService
    {
        private readonly string _connectionString;
        private readonly string _serviceId;
        private readonly DateTime _creationTime;
        private bool _isConnected;
        private bool _disposed;

        public MySqlDatabaseService(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

            _connectionString = connectionString;
            _serviceId = $"MySql-{Guid.NewGuid():N}";
            _creationTime = DateTime.UtcNow;
        }

        public string GetId() => _serviceId;
        public DateTime GetCreationTime() => _creationTime;
        public string GetConnectionString() => _connectionString;

        public void Connect()
        {
            ThrowIfDisposed();
            _isConnected = true;
            Console.WriteLine($"[{_serviceId}] Connected to MySQL Database");
        }

        public void Disconnect()
        {
            ThrowIfDisposed();
            _isConnected = false;
            Console.WriteLine($"[{_serviceId}] Disconnected from MySQL");
        }

        public void Execute()
        {
            ThrowIfDisposed();
            if (!_isConnected)
                throw new InvalidOperationException("Cannot execute queries on disconnected database service.");

            Console.WriteLine($"[{_serviceId}] Executing MySQL query...");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(MySqlDatabaseService));
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                if (_isConnected)
                    Disconnect();
                _disposed = true;
            }
        }
    }

    /// <summary>
    /// Abstract factory for creating database services with extensibility and configuration support.
    /// Implements factory method pattern while supporting dependency injection.
    /// </summary>
    public abstract class DatabaseServiceFactory
    {
        protected readonly Dictionary<string, object> _config;
        protected readonly string _factoryId;

        protected DatabaseServiceFactory(Dictionary<string, object> config = null)
        {
            _config = config ?? new Dictionary<string, object>();
            _factoryId = $"Factory-{Guid.NewGuid():N}";
        }

        /// <summary>
        /// Factory Method - Subclasses override to create specific database service types.
        /// </summary>
        public abstract IDatabaseService CreateDatabaseService();

        public virtual void Initialize()
        {
            Console.WriteLine($"[{_factoryId}] Database factory initialized");
        }

        public string GetFactoryId() => _factoryId;
    }

    public class SqlServerDatabaseServiceFactory : DatabaseServiceFactory
    {
        public SqlServerDatabaseServiceFactory(Dictionary<string, object> config = null) : base(config) { }

        public override IDatabaseService CreateDatabaseService()
        {
            var connectionString = _config.ContainsKey("ConnectionString")
                ? _config["ConnectionString"].ToString()
                : "Server=localhost;Database=default;";

            return new SqlServerDatabaseService(connectionString);
        }
    }

    public class MySqlDatabaseServiceFactory : DatabaseServiceFactory
    {
        public MySqlDatabaseServiceFactory(Dictionary<string, object> config = null) : base(config) { }

        public override IDatabaseService CreateDatabaseService()
        {
            var connectionString = _config.ContainsKey("ConnectionString")
                ? _config["ConnectionString"].ToString()
                : "Server=localhost;Database=default;";

            return new MySqlDatabaseService(connectionString);
        }
    }

    /// <summary>
    /// Parameterized Factory - Modern approach using factory method registration.
    /// Supports dependency injection and configuration-driven object creation.
    /// </summary>
    public class ParameterizedDatabaseServiceFactory
    {
        private static readonly ConcurrentDictionary<string, Func<Dictionary<string, object>, IDatabaseService>> 
            _factories = new ConcurrentDictionary<string, Func<Dictionary<string, object>, IDatabaseService>>();

        static ParameterizedDatabaseServiceFactory()
        {
            // Register built-in factories
            Register("sqlserver", config => new SqlServerDatabaseService(
                config?.ContainsKey("ConnectionString") == true 
                    ? config["ConnectionString"].ToString() 
                    : "Server=localhost;"));

            Register("mysql", config => new MySqlDatabaseService(
                config?.ContainsKey("ConnectionString") == true 
                    ? config["ConnectionString"].ToString() 
                    : "Server=localhost;"));
        }

        /// <summary>
        /// Register a custom factory method for a specific database type.
        /// Thread-safe implementation for enterprise scenarios.
        /// </summary>
        public static void Register(string databaseType, Func<Dictionary<string, object>, IDatabaseService> factory)
        {
            if (string.IsNullOrWhiteSpace(databaseType) || factory == null)
                throw new ArgumentException("Database type and factory cannot be null.");

            _factories.AddOrUpdate(databaseType, factory, (_, __) => factory);
        }

        /// <summary>
        /// Create a database service using the registered factory method.
        /// </summary>
        public static IDatabaseService Create(string databaseType, Dictionary<string, object> config = null)
        {
            if (string.IsNullOrWhiteSpace(databaseType))
                throw new ArgumentException("Database type cannot be null or empty.", nameof(databaseType));

            if (!_factories.TryGetValue(databaseType.ToLower(), out var factory))
                throw new InvalidOperationException($"No factory registered for database type: {databaseType}");

            return factory(config);
        }

        public static IEnumerable<string> GetRegisteredTypes() => _factories.Keys;
    }
}
