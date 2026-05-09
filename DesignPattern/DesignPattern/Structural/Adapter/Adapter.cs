using System;
using System.Collections.Generic;

namespace DesignPattern.Structural.Adapter
{
    /// <summary>
    /// Enterprise-grade Adapter Pattern with currency conversion, transaction tracking, and error handling.
    /// Converts the interface of a class into another interface clients expect.
    /// Enables seamless integration of incompatible systems while maintaining abstraction.
    /// Suitable for: Legacy system integration, third-party APIs, payment processors, and cross-platform support.
    /// </summary>

    /// <summary>
    /// Standard payment processor interface expected by enterprise applications.
    /// </summary>
    public interface IPaymentProcessor
    {
        string ProcessorId { get; }
        decimal ProcessPayment(decimal amount, string currency, string reference);
        bool RefundPayment(string transactionId, decimal amount);
        PaymentStatus GetTransactionStatus(string transactionId);
    }

    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed,
        Refunded,
        Unknown
    }

    public class Transaction
    {
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Reference { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime Timestamp { get; set; }
    }

    /// <summary>
    /// Legacy PayPal API with different interface.
    /// Cannot be modified - third-party dependency.
    /// </summary>
    public class LegacyPayPalAPI
    {
        private readonly Dictionary<string, Transaction> _transactions;

        public LegacyPayPalAPI()
        {
            _transactions = new Dictionary<string, Transaction>();
        }

        public string SendPayment(double amount, string note)
        {
            var txnId = $"PAYPAL-{Guid.NewGuid():N}";
            _transactions[txnId] = new Transaction
            {
                TransactionId = txnId,
                Amount = (decimal)amount,
                Currency = "USD",
                Reference = note,
                Status = PaymentStatus.Completed,
                Timestamp = DateTime.UtcNow
            };
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ PayPal Legacy API: Sent ${amount} - TxnID: {txnId}");
            Console.ResetColor();
            return txnId;
        }

        public bool RefundTransaction(string txnId)
        {
            if (_transactions.TryGetValue(txnId, out var txn))
            {
                txn.Status = PaymentStatus.Refunded;
                Console.WriteLine($"✓ PayPal Legacy API: Refunded transaction {txnId}");
                return true;
            }
            return false;
        }

        public double GetTransactionAmount(string txnId)
        {
            return _transactions.TryGetValue(txnId, out var txn) ? (double)txn.Amount : 0;
        }
    }

    /// <summary>
    /// Adapter: Converts PayPal legacy API to standard IPaymentProcessor interface.
    /// Handles currency conversion and error handling transparently.
    /// </summary>
    public class PayPalAdapter : IPaymentProcessor
    {
        private readonly LegacyPayPalAPI _legacyAPI;
        private readonly Dictionary<string, decimal> _exchangeRates;
        private readonly List<string> _auditLog;

        public string ProcessorId => $"PayPalAdapter-{Guid.NewGuid():N}";

        public PayPalAdapter()
        {
            _legacyAPI = new LegacyPayPalAPI();
            _exchangeRates = new Dictionary<string, decimal>
            {
                { "USD", 1.0m },
                { "EUR", 0.92m },
                { "GBP", 0.73m },
                { "JPY", 0.0066m }
            };
            _auditLog = new List<string>();
        }

        public decimal ProcessPayment(decimal amount, string currency, string reference)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.", nameof(amount));

            try
            {
                var usdAmount = ConvertToUSD(amount, currency);
                var txnId = _legacyAPI.SendPayment((double)usdAmount, reference);
                _auditLog.Add($"[{DateTime.UtcNow:O}] Payment processed: {amount} {currency} -> {usdAmount} USD (Ref: {reference})");
                return usdAmount;
            }
            catch (Exception ex)
            {
                _auditLog.Add($"[{DateTime.UtcNow:O}] Payment failed: {ex.Message}");
                throw;
            }
        }

        public bool RefundPayment(string transactionId, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
                throw new ArgumentException("Transaction ID cannot be null or empty.", nameof(transactionId));

            try
            {
                var result = _legacyAPI.RefundTransaction(transactionId);
                _auditLog.Add($"[{DateTime.UtcNow:O}] Refund requested: {transactionId} - {(result ? "Success" : "Failed")}");
                return result;
            }
            catch (Exception ex)
            {
                _auditLog.Add($"[{DateTime.UtcNow:O}] Refund failed: {ex.Message}");
                return false;
            }
        }

        public PaymentStatus GetTransactionStatus(string transactionId)
        {
            var amount = _legacyAPI.GetTransactionAmount(transactionId);
            return amount > 0 ? PaymentStatus.Completed : PaymentStatus.Unknown;
        }

        private decimal ConvertToUSD(decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
                currency = "USD";

            if (!_exchangeRates.TryGetValue(currency.ToUpper(), out var rate))
                throw new NotSupportedException($"Currency '{currency}' not supported.");

            return amount * rate;
        }

        public IReadOnlyList<string> GetAuditLog() => _auditLog.AsReadOnly();
    }

    /// <summary>
    /// Alternative payment processor (Stripe) - Different API, different interface.
    /// </summary>
    public class StripePaymentAPI
    {
        private readonly Dictionary<string, Transaction> _charges;

        public StripePaymentAPI()
        {
            _charges = new Dictionary<string, Transaction>();
        }

        public string ChargeCard(decimal amountInCents, string cardToken, string description)
        {
            if (amountInCents <= 0)
                throw new ArgumentException("Amount must be positive.");

            var chargeId = $"ch_{Guid.NewGuid():N}";
            _charges[chargeId] = new Transaction
            {
                TransactionId = chargeId,
                Amount = amountInCents / 100,
                Currency = "USD",
                Reference = description,
                Status = PaymentStatus.Completed,
                Timestamp = DateTime.UtcNow
            };
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"✓ Stripe API: Charged ${amountInCents / 100m} - Charge ID: {chargeId}");
            Console.ResetColor();
            return chargeId;
        }

        public bool ReleaseHold(string chargeId)
        {
            if (_charges.TryGetValue(chargeId, out var charge))
            {
                charge.Status = PaymentStatus.Refunded;
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// Adapter: Converts Stripe API to standard IPaymentProcessor interface.
    /// </summary>
    public class StripeAdapter : IPaymentProcessor
    {
        private readonly StripePaymentAPI _stripeAPI;

        public string ProcessorId => $"StripeAdapter-{Guid.NewGuid():N}";

        public StripeAdapter()
        {
            _stripeAPI = new StripePaymentAPI();
        }

        public decimal ProcessPayment(decimal amount, string currency, string reference)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.", nameof(amount));

            // Stripe works in cents
            var amountInCents = (int)(amount * 100);
            var chargeId = _stripeAPI.ChargeCard(amountInCents, "tok_visa", reference);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"💳 Stripe: Processed {currency} {amount} (Charge: {chargeId})");
            Console.ResetColor();
            return amount;
        }

        public bool RefundPayment(string transactionId, decimal amount)
        {
            return _stripeAPI.ReleaseHold(transactionId);
        }

        public PaymentStatus GetTransactionStatus(string transactionId)
        {
            return PaymentStatus.Completed;
        }
    }

    /// <summary>
    /// Payment gateway that uses adapters to support multiple payment processors.
    /// Demonstrates flexibility and extensibility of adapter pattern.
    /// </summary>
    public class PaymentGateway
    {
        private readonly Dictionary<string, IPaymentProcessor> _processors;
        private readonly List<Transaction> _transactionHistory;

        public PaymentGateway()
        {
            _processors = new Dictionary<string, IPaymentProcessor>();
            _transactionHistory = new List<Transaction>();
        }

        public void RegisterProcessor(string name, IPaymentProcessor processor)
        {
            if (string.IsNullOrWhiteSpace(name) || processor == null)
                throw new ArgumentException("Name and processor cannot be null.");

            _processors[name] = processor;
            Console.WriteLine($"✓ Payment processor '{name}' registered");
        }

        public decimal ProcessPayment(string processorName, decimal amount, string currency, string reference)
        {
            if (!_processors.TryGetValue(processorName, out var processor))
                throw new KeyNotFoundException($"Payment processor '{processorName}' not found.");

            return processor.ProcessPayment(amount, currency, reference);
        }

        public bool RefundPayment(string processorName, string transactionId, decimal amount)
        {
            if (!_processors.TryGetValue(processorName, out var processor))
                throw new KeyNotFoundException($"Payment processor '{processorName}' not found.");

            return processor.RefundPayment(transactionId, amount);
        }

        public IEnumerable<string> GetAvailableProcessors() => _processors.Keys;
    }
}
