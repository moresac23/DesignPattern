namespace DesignPattern.Behavioral.Strategy
{
    /// <summary>
    /// Strategy Pattern - Defines a family of algorithms, encapsulates each one, and makes them interchangeable.
    /// </summary>
    public interface IStrategy
    {
        void Execute();
    }

    public class ConcreteStrategyA : IStrategy
    {
        public void Execute()
        {
            Console.WriteLine("Strategy A: Executing algorithm A");
        }
    }

    public class ConcreteStrategyB : IStrategy
    {
        public void Execute()
        {
            Console.WriteLine("Strategy B: Executing algorithm B");
        }
    }

    public class Context
    {
        private IStrategy _strategy;

        public Context(IStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ExecuteStrategy()
        {
            _strategy.Execute();
        }
    }

    // Payment strategy example
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    public class CreditCardPayment : IPaymentStrategy
    {
        private string _cardNumber;
        private string _cardHolder;

        public CreditCardPayment(string cardNumber, string cardHolder)
        {
            _cardNumber = cardNumber;
            _cardHolder = cardHolder;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paying ${amount} with Credit Card: {_cardNumber} ({_cardHolder})");
        }
    }

    public class PayPalPayment : IPaymentStrategy
    {
        private string _email;

        public PayPalPayment(string email)
        {
            _email = email;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paying ${amount} via PayPal: {_email}");
        }
    }

    public class CryptoCurrencyPayment : IPaymentStrategy
    {
        private string _walletAddress;

        public CryptoCurrencyPayment(string walletAddress)
        {
            _walletAddress = walletAddress;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paying ${amount} with Cryptocurrency to wallet: {_walletAddress}");
        }
    }

    public class ShoppingCart
    {
        private IPaymentStrategy _paymentStrategy;
        private decimal _totalAmount;

        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            _paymentStrategy = strategy;
        }

        public void AddItem(decimal price)
        {
            _totalAmount += price;
        }

        public void Checkout()
        {
            if (_paymentStrategy == null)
            {
                Console.WriteLine("Please set a payment method");
                return;
            }
            _paymentStrategy.Pay(_totalAmount);
            _totalAmount = 0;
        }
    }
}
