using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace DesignPattern.Structural.Proxy
{
    /// <summary>
    /// Enterprise-grade Proxy Pattern with access control, caching, logging, and performance monitoring.
    /// Provides a surrogate or placeholder for another object to control access, lazy loading, or add cross-cutting concerns.
    /// Types: Protection Proxy (access control), Virtual Proxy (lazy loading), Logging Proxy, Caching Proxy, Remote Proxy.
    /// Benefits: Lazy initialization, access control, logging, caching, and performance metrics.
    /// Suitable for: Database access, resource-heavy operations, access control, API calls, and monitoring.
    /// </summary>

    /// <summary>
    /// Represents a secure resource with operations and audit trails.
    /// </summary>
    public interface ISecureResource
    {
        void Execute(string operation);
        string GetResourceInfo();
    }

    /// <summary>
    /// Real secure resource implementation.
    /// </summary>
    public class SecureResource : ISecureResource
    {
        private readonly string _resourceId;
        private readonly DateTime _createdAt;

        public SecureResource()
        {
            _resourceId = $"Resource-{Guid.NewGuid():N}";
            _createdAt = DateTime.UtcNow;
        }

        public void Execute(string operation)
        {
            Console.WriteLine($"🔒 Executing operation: {operation} on {_resourceId}");
        }

        public string GetResourceInfo()
        {
            return $"Secure Resource [{_resourceId}] created at {_createdAt:O}";
        }
    }

    /// <summary>
    /// Protection Proxy - Controls access to a resource based on user permissions.
    /// Implements access control and audit logging.
    /// </summary>
    public class ProtectionProxy : ISecureResource
    {
        private SecureResource _realResource;
        private readonly string _userId;
        private readonly HashSet<string> _allowedOperations;
        private readonly List<AuditLog> _auditLogs;

        public class AuditLog
        {
            public string UserId { get; set; }
            public string Operation { get; set; }
            public bool Success { get; set; }
            public DateTime Timestamp { get; set; }
        }

        public ProtectionProxy(string userId, params string[] allowedOperations)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            _userId = userId;
            _allowedOperations = new HashSet<string>(allowedOperations ?? Array.Empty<string>());
            _auditLogs = new List<AuditLog>();
        }

        public void Execute(string operation)
        {
            var success = false;
            try
            {
                if (!_allowedOperations.Contains(operation))
                {
                    throw new UnauthorizedAccessException($"User '{_userId}' is not allowed to perform operation: {operation}");
                }

                if (_realResource == null)
                    _realResource = new SecureResource();

                _realResource.Execute(operation);
                success = true;
            }
            finally
            {
                RecordAuditLog(operation, success);
            }
        }

        public string GetResourceInfo()
        {
            if (_realResource == null)
                _realResource = new SecureResource();
            return _realResource.GetResourceInfo();
        }

        private void RecordAuditLog(string operation, bool success)
        {
            _auditLogs.Add(new AuditLog
            {
                UserId = _userId,
                Operation = operation,
                Success = success,
                Timestamp = DateTime.UtcNow
            });
        }

        public IReadOnlyList<AuditLog> GetAuditLogs() => _auditLogs.AsReadOnly();
    }

    /// <summary>
    /// Virtual Proxy - Provides lazy loading of expensive resources.
    /// Image is only loaded when Display() is called, not during proxy instantiation.
    /// </summary>
    public interface IImage
    {
        void Display();
        string GetImagePath();
        long GetFileSize();
    }

    public class RealImage : IImage
    {
        private readonly string _imagePath;
        private readonly byte[] _imageData;
        private readonly DateTime _loadedAt;

        public RealImage(string imagePath)
        {
            _imagePath = imagePath ?? throw new ArgumentNullException(nameof(imagePath));
            // Simulate expensive I/O operation
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"💿 Loading image from disk: {imagePath}...");
            Console.ResetColor();
            System.Threading.Thread.Sleep(100); // Simulate disk I/O
            _imageData = new byte[1024 * 1024]; // 1 MB
            _loadedAt = DateTime.UtcNow;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Image loaded successfully ({_imageData.Length / (1024 * 1024)}MB)");
            Console.ResetColor();
        }

        public void Display()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"🖼️  Displaying image: {_imagePath}");
            Console.ResetColor();
        }

        public string GetImagePath() => _imagePath;
        public long GetFileSize() => _imageData.Length;
    }

    /// <summary>
    /// Virtual Proxy for images - Delays expensive loading until actually needed.
    /// Performance optimization: Multiple proxy instances don't load images until displayed.
    /// </summary>
    public class ImageProxy : IImage
    {
        private readonly string _imagePath;
        private RealImage _realImage;
        private readonly Stopwatch _stopwatch;

        public ImageProxy(string imagePath)
        {
            _imagePath = imagePath ?? throw new ArgumentNullException(nameof(imagePath));
            _stopwatch = new Stopwatch();
        }

        public void Display()
        {
            _stopwatch.Start();
            if (_realImage == null)
            {
                _realImage = new RealImage(_imagePath);
            }
            _realImage.Display();
            _stopwatch.Stop();
            Console.WriteLine($"⏱️  Load and display time: {_stopwatch.ElapsedMilliseconds}ms");
        }

        public string GetImagePath() => _imagePath;

        public long GetFileSize()
        {
            if (_realImage == null)
                return 0; // Size unknown until loaded
            return _realImage.GetFileSize();
        }

        public bool IsLoaded => _realImage != null;
    }

    /// <summary>
    /// Caching Proxy - Caches results of expensive operations.
    /// Reduces repeated operations on expensive resources.
    /// </summary>
    public interface IDataService
    {
        string GetData(string key);
        void SetData(string key, string value);
    }

    public class RealDataService : IDataService
    {
        public string GetData(string key)
        {
            // Simulate expensive database query
            Console.WriteLine($"🔍 Querying database for key: {key}...");
            System.Threading.Thread.Sleep(500);
            return $"Data for {key}";
        }

        public void SetData(string key, string value)
        {
            Console.WriteLine($"💾 Persisting to database: {key} = {value}");
        }
    }

    /// <summary>
    /// Caching Proxy - Caches query results to reduce expensive operations.
    /// Thread-safe implementation using ConcurrentDictionary.
    /// </summary>
    public class CachingDataServiceProxy : IDataService
    {
        private readonly RealDataService _realService;
        private readonly ConcurrentDictionary<string, (string Value, DateTime CachedAt)> _cache;
        private readonly TimeSpan _cacheDuration;

        public CachingDataServiceProxy(TimeSpan? cacheDuration = null)
        {
            _realService = new RealDataService();
            _cache = new ConcurrentDictionary<string, (string, DateTime)>();
            _cacheDuration = cacheDuration ?? TimeSpan.FromMinutes(5);
        }

        public string GetData(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Key cannot be null or empty.", nameof(key));

            // Check cache
            if (_cache.TryGetValue(key, out var cached))
            {
                if (DateTime.UtcNow - cached.CachedAt < _cacheDuration)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✓ Cache hit for key: {key}");
                    Console.ResetColor();
                    return cached.Value;
                }
                else
                {
                    // Cache expired
                    _cache.TryRemove(key, out _);
                }
            }

            // Cache miss - fetch from real service
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"✗ Cache miss for key: {key}");
            Console.ResetColor();
            var data = _realService.GetData(key);
            _cache[key] = (data, DateTime.UtcNow);
            return data;
        }

        public void SetData(string key, string value)
        {
            _realService.SetData(key, value);
            _cache.TryRemove(key, out _); // Invalidate cache
        }

        public void ClearCache()
        {
            _cache.Clear();
            Console.WriteLine("🗑️  Cache cleared");
        }

        public int GetCacheSize() => _cache.Count;
    }

    /// <summary>
    /// Logging Proxy - Logs all operations for audit and debugging.
    /// </summary>
    public interface IOperation
    {
        void Execute(string action);
        string GetStatus();
    }

    public class Operation : IOperation
    {
        private string _status = "Idle";

        public void Execute(string action)
        {
            _status = $"Executing: {action}";
        }

        public string GetStatus() => _status;
    }

    /// <summary>
    /// Logging Proxy - Wraps operations and logs all calls for audit purposes.
    /// </summary>
    public class LoggingOperationProxy : IOperation
    {
        private readonly Operation _realOperation;
        private readonly List<string> _operationLog;

        public LoggingOperationProxy()
        {
            _realOperation = new Operation();
            _operationLog = new List<string>();
        }

        public void Execute(string action)
        {
            var timestamp = DateTime.UtcNow;
            try
            {
                _realOperation.Execute(action);
                var logEntry = $"[{timestamp:O}] ✓ Successfully executed: {action}";
                _operationLog.Add(logEntry);
                Console.WriteLine(logEntry);
            }
            catch (Exception ex)
            {
                var logEntry = $"[{timestamp:O}] ✗ Failed to execute: {action} - {ex.Message}";
                _operationLog.Add(logEntry);
                Console.WriteLine(logEntry);
                throw;
            }
        }

        public string GetStatus() => _realOperation.GetStatus();

        public IReadOnlyList<string> GetOperationLog() => _operationLog.AsReadOnly();
    }

    /// <summary>
    /// Performance Monitoring Proxy - Tracks performance metrics of operations.
    /// </summary>
    public class PerformanceMonitoringProxy : IOperation
    {
        private readonly Operation _realOperation;
        private readonly Dictionary<string, PerformanceMetrics> _metrics;

        public class PerformanceMetrics
        {
            public long TotalExecutionTimeMs { get; set; }
            public int ExecutionCount { get; set; }
            public long AverageExecutionTimeMs => ExecutionCount > 0 ? TotalExecutionTimeMs / ExecutionCount : 0;
            public long MaxExecutionTimeMs { get; set; }
            public long MinExecutionTimeMs { get; set; } = long.MaxValue;
        }

        public PerformanceMonitoringProxy()
        {
            _realOperation = new Operation();
            _metrics = new Dictionary<string, PerformanceMetrics>();
        }

        public void Execute(string action)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                _realOperation.Execute(action);
            }
            finally
            {
                stopwatch.Stop();
                RecordMetric(action, stopwatch.ElapsedMilliseconds);
            }
        }

        public string GetStatus() => _realOperation.GetStatus();

        private void RecordMetric(string action, long elapsedMs)
        {
            if (!_metrics.ContainsKey(action))
            {
                _metrics[action] = new PerformanceMetrics();
            }

            var metric = _metrics[action];
            metric.TotalExecutionTimeMs += elapsedMs;
            metric.ExecutionCount++;
            metric.MaxExecutionTimeMs = Math.Max(metric.MaxExecutionTimeMs, elapsedMs);
            metric.MinExecutionTimeMs = Math.Min(metric.MinExecutionTimeMs, elapsedMs);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"⏱️  [{action}] Execution time: {elapsedMs}ms (Avg: {metric.AverageExecutionTimeMs}ms)");
            Console.ResetColor();
        }

        public IReadOnlyDictionary<string, PerformanceMetrics> GetMetrics() => 
            new Dictionary<string, PerformanceMetrics>(_metrics);
    }
}
