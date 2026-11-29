namespace DesignPattern.SOLID;

// Single Responsibility Principle
public sealed class Invoice
{
    public required string Number { get; init; }
    public required decimal Amount { get; init; }
}

public sealed class InvoiceCalculator
{
    public decimal CalculateTotal(IEnumerable<Invoice> invoices) =>
        invoices.Sum(invoice => invoice.Amount);
}

public sealed class InvoiceFormatter
{
    public string Format(Invoice invoice) => $"Invoice {invoice.Number}: {invoice.Amount:C}";
}

public sealed class InvoiceRepository
{
    public void Save(Invoice invoice) =>
        Console.WriteLine($"Saved {invoice.Number}");
}

// Open/Closed Principle
public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}

public sealed class RegularDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount;
}

public sealed class PremiumDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}

public sealed class SeasonalDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

public sealed class DiscountCalculator
{
    public decimal Calculate(decimal amount, IDiscountPolicy policy) =>
        policy.Apply(amount);
}

// Liskov Substitution Principle
public abstract class Bird
{
    public abstract void Move();
}

public sealed class FlyingBird : Bird
{
    public override void Move() => Console.WriteLine("Flying");
}

public sealed class WalkingBird : Bird
{
    public override void Move() => Console.WriteLine("Walking");
}

// Interface Segmentation Principle
public interface IWorkable
{
    void Work();
}

public interface IEatable
{
    void Eat();
}

public sealed class Employee : IWorkable, IEatable
{
    public void Work() => Console.WriteLine("Employee working");
    public void Eat() => Console.WriteLine("Employee eating");
}

public sealed class Robot : IWorkable
{
    public void Work() => Console.WriteLine("Robot working");
}

// Dependency Inversion Principle
public interface IMessageSender
{
    Task SendAsync(string recipient, string message, CancellationToken cancellationToken = default);
}

public sealed class ConsoleMessageSender : IMessageSender
{
    public Task SendAsync(string recipient, string message, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"To {recipient}: {message}");
        return Task.CompletedTask;
    }
}

public sealed class NotificationService
{
    private readonly IMessageSender _sender;

    public NotificationService(IMessageSender sender)
    {
        _sender = sender;
    }

    public Task NotifyAsync(string recipient, string message, CancellationToken cancellationToken = default) =>
        _sender.SendAsync(recipient, message, cancellationToken);
}
