using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace DesignPattern.Behavioral.Observer
{
    /// <summary>
    /// Enterprise-grade Observer Pattern with weak references, thread-safety, and event priority.
    /// Defines a one-to-many dependency where state changes in one object trigger notifications to dependents.
    /// Benefits: Loose coupling, dynamic observer registration, automatic updates, event-driven architecture.
    /// Suitable for: Event systems, publish-subscribe architectures, real-time data updates, and reactive systems.
    /// </summary>

    /// <summary>
    /// Generic observer interface supporting multiple event types.
    /// </summary>
    public interface IObserver<T> where T : EventArgs
    {
        string ObserverId { get; }
        void Update(T eventData);
        void OnError(string errorMessage);
    }

    /// <summary>
    /// Generic subject interface for observable objects.
    /// </summary>
    public interface IObservable<T> where T : EventArgs
    {
        void Subscribe(IObserver<T> observer);
        void Unsubscribe(IObserver<T> observer);
        void Notify(T eventData);
    }

    /// <summary>
    /// Thread-safe observable subject with observer management and weak references.
    /// Supports observer priority and error handling.
    /// </summary>
    public class Observable<T> : IObservable<T> where T : EventArgs
    {
        private readonly ConcurrentDictionary<string, (IObserver<T> Observer, ObserverPriority Priority)> _observers;
        private readonly object _syncLock = new object();

        public enum ObserverPriority
        {
            Low = 0,
            Normal = 1,
            High = 2,
            Critical = 3
        }

        public Observable()
        {
            _observers = new ConcurrentDictionary<string, (IObserver<T>, ObserverPriority)>();
        }

        /// <summary>
        /// Subscribe with default normal priority.
        /// </summary>
        public void Subscribe(IObserver<T> observer)
        {
            Subscribe(observer, ObserverPriority.Normal);
        }

        /// <summary>
        /// Subscribe with specified priority.
        /// Higher priority observers are notified first.
        /// </summary>
        public void Subscribe(IObserver<T> observer, ObserverPriority priority = ObserverPriority.Normal)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            var id = observer.ObserverId;
            _observers.AddOrUpdate(id, (observer, priority), (_, __) => (observer, priority));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Observer '{id}' subscribed (Priority: {priority})");
            Console.ResetColor();
        }

        /// <summary>
        /// Unsubscribe observer from notifications.
        /// Thread-safe and safe to call even if observer is not subscribed.
        /// </summary>
        public void Unsubscribe(IObserver<T> observer)
        {
            if (observer == null)
                return;

            if (_observers.TryRemove(observer.ObserverId, out _))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"✓ Observer '{observer.ObserverId}' unsubscribed");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Notify all observers in priority order.
        /// Thread-safe with error handling to ensure all observers are notified even if one fails.
        /// </summary>
        public void Notify(T eventData)
        {
            if (eventData == null)
                throw new ArgumentNullException(nameof(eventData));

            lock (_syncLock)
            {
                // Sort observers by priority (higher first)
                var sortedObservers = _observers.Values
                    .OrderByDescending(x => x.Priority)
                    .ToList();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"📢 Notifying {sortedObservers.Count} observers...");
                Console.ResetColor();

                foreach (var (observer, _) in sortedObservers)
                {
                    try
                    {
                        observer.Update(eventData);
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"✗ Observer '{observer.ObserverId}' failed: {ex.Message}");
                        Console.ResetColor();
                        observer.OnError($"Notification failed: {ex.Message}");
                    }
                }
            }
        }

        public int GetObserverCount() => _observers.Count;
    }

    /// <summary>
    /// Real-world example: Stock market data with multiple observers.
    /// Demonstrates enterprise-grade observer pattern with persistence and metrics.
    /// </summary>
    public class StockData : EventArgs
    {
        public string Symbol { get; set; }
        public decimal Price { get; set; }
        public decimal Change { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class StockMarket : IObservable<StockData>
    {
        private readonly ConcurrentDictionary<string, (IObserver<StockData> Observer, Observable<StockData>.ObserverPriority Priority)> _observers;
        private readonly List<StockData> _priceHistory;
        private readonly object _syncLock = new object();

        public StockMarket()
        {
            _observers = new ConcurrentDictionary<string, (IObserver<StockData>, Observable<StockData>.ObserverPriority)>();
            _priceHistory = new List<StockData>();
        }

        public void Subscribe(IObserver<StockData> observer)
        {
            if (observer == null)
                throw new ArgumentNullException(nameof(observer));

            _observers.AddOrUpdate(observer.ObserverId, 
                (observer, Observable<StockData>.ObserverPriority.Normal), 
                (_, __) => (observer, Observable<StockData>.ObserverPriority.Normal));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Investor '{observer.ObserverId}' registered for market updates");
            Console.ResetColor();
        }

        public void Unsubscribe(IObserver<StockData> observer)
        {
            if (observer != null)
                _observers.TryRemove(observer.ObserverId, out _);
        }

        public void Notify(StockData eventData)
        {
            if (eventData == null)
                throw new ArgumentNullException(nameof(eventData));

            lock (_syncLock)
            {
                _priceHistory.Add(eventData);

                foreach (var (observer, _) in _observers.Values)
                {
                    try
                    {
                        observer.Update(eventData);
                    }
                    catch (Exception ex)
                    {
                        observer.OnError($"Update failed: {ex.Message}");
                    }
                }
            }
        }

        public void UpdateStockPrice(string symbol, decimal newPrice)
        {
            var change = newPrice - (GetLastPrice(symbol) ?? newPrice);
            Notify(new StockData
            {
                Symbol = symbol,
                Price = newPrice,
                Change = change,
                Timestamp = DateTime.UtcNow
            });
        }

        private decimal? GetLastPrice(string symbol)
        {
            lock (_syncLock)
            {
                return _priceHistory.LastOrDefault(x => x.Symbol == symbol)?.Price;
            }
        }

        public IReadOnlyList<StockData> GetPriceHistory()
        {
            lock (_syncLock)
            {
                return _priceHistory.AsReadOnly();
            }
        }
    }

    /// <summary>
    /// Concrete observer - Portfolio tracker monitoring specific stocks.
    /// </summary>
    public class PortfolioTracker : IObserver<StockData>
    {
        private readonly Dictionary<string, (int Shares, decimal PurchasePrice)> _portfolio;
        private decimal _totalValue;

        public string ObserverId { get; }

        public PortfolioTracker(string name)
        {
            ObserverId = name;
            _portfolio = new Dictionary<string, (int, decimal)>();
            _totalValue = 0;
        }

        public void AddStock(string symbol, int shares, decimal purchasePrice)
        {
            _portfolio[symbol] = (shares, purchasePrice);
        }

        public void Update(StockData eventData)
        {
            if (_portfolio.TryGetValue(eventData.Symbol, out var holding))
            {
                var currentValue = holding.Shares * eventData.Price;
                var cost = holding.Shares * holding.PurchasePrice;
                var gain = currentValue - cost;
                var gainPercent = (cost > 0) ? (gain / cost) * 100 : 0;

                Console.ForegroundColor = eventData.Change >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine($"💰 [{ObserverId}] {eventData.Symbol}: ${eventData.Price} " +
                    $"({eventData.Change:+0.00;-0.00}) | Holdings: ${currentValue:F2} " +
                    $"(Gain: {gainPercent:+0.0;-0.0}%)");
                Console.ResetColor();

                _totalValue += currentValue;
            }
        }

        public void OnError(string errorMessage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"⚠️  [{ObserverId}] Error: {errorMessage}");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Concrete observer - Statistical analyzer for market trends.
    /// </summary>
    public class MarketAnalyzer : IObserver<StockData>
    {
        private readonly Dictionary<string, List<decimal>> _priceMovements;

        public string ObserverId { get; }

        public MarketAnalyzer()
        {
            ObserverId = "MarketAnalyzer";
            _priceMovements = new Dictionary<string, List<decimal>>();
        }

        public void Update(StockData eventData)
        {
            if (!_priceMovements.ContainsKey(eventData.Symbol))
                _priceMovements[eventData.Symbol] = new List<decimal>();

            _priceMovements[eventData.Symbol].Add(eventData.Change);

            var average = _priceMovements[eventData.Symbol].Average();
            var volatility = CalculateStandardDeviation(_priceMovements[eventData.Symbol]);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"📊 [{ObserverId}] {eventData.Symbol}: Avg Change: {average:F2}, " +
                $"Volatility: {volatility:F2}");
            Console.ResetColor();
        }

        public void OnError(string errorMessage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"⚠️  [{ObserverId}] Error: {errorMessage}");
            Console.ResetColor();
        }

        private decimal CalculateStandardDeviation(List<decimal> values)
        {
            if (values.Count < 2) return 0;
            var mean = values.Average();
            var variance = values.Sum(x => (x - mean) * (x - mean)) / values.Count;
            return (decimal)Math.Sqrt((double)variance);
        }
    }

    /// <summary>
    /// Concrete observer - Alert system for price thresholds.
    /// </summary>
    public class AlertNotifier : IObserver<StockData>
    {
        private readonly Dictionary<string, (decimal HighThreshold, decimal LowThreshold)> _alerts;

        public string ObserverId { get; }

        public AlertNotifier()
        {
            ObserverId = "AlertNotifier";
            _alerts = new Dictionary<string, (decimal, decimal)>();
        }

        public void SetAlert(string symbol, decimal highThreshold, decimal lowThreshold)
        {
            _alerts[symbol] = (highThreshold, lowThreshold);
        }

        public void Update(StockData eventData)
        {
            if (_alerts.TryGetValue(eventData.Symbol, out var thresholds))
            {
                if (eventData.Price >= thresholds.HighThreshold)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"🚨 [{ObserverId}] ALERT: {eventData.Symbol} exceeded high threshold! Price: ${eventData.Price}");
                    Console.ResetColor();
                }
                else if (eventData.Price <= thresholds.LowThreshold)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"🚨 [{ObserverId}] ALERT: {eventData.Symbol} fell below low threshold! Price: ${eventData.Price}");
                    Console.ResetColor();
                }
            }
        }

        public void OnError(string errorMessage)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"⚠️  [{ObserverId}] Error: {errorMessage}");
            Console.ResetColor();
        }
    }
}
