namespace DesignPattern.Structural.Decorator
{
    /// <summary>
    /// Decorator Pattern - Attaches additional responsibilities to an object dynamically.
    /// </summary>
    public interface IComponent
    {
        void Operation();
    }

    public class ConcreteComponent : IComponent
    {
        public void Operation()
        {
            Console.WriteLine("ConcreteComponent.Operation()");
        }
    }

    public abstract class Decorator : IComponent
    {
        protected IComponent _component;

        public Decorator(IComponent component)
        {
            _component = component;
        }

        public virtual void Operation()
        {
            if (_component != null)
                _component.Operation();
        }
    }

    public class ConcreteDecoratorA : Decorator
    {
        public ConcreteDecoratorA(IComponent component) : base(component)
        {
        }

        public override void Operation()
        {
            Console.WriteLine("ConcreteDecoratorA Before");
            base.Operation();
            Console.WriteLine("ConcreteDecoratorA After");
        }
    }

    public class ConcreteDecoratorB : Decorator
    {
        public ConcreteDecoratorB(IComponent component) : base(component)
        {
        }

        public override void Operation()
        {
            Console.WriteLine("ConcreteDecoratorB Before");
            base.Operation();
            Console.WriteLine("ConcreteDecoratorB After");
        }
    }

    // Coffee example
    public interface ICoffee
    {
        string GetDescription();
        decimal GetCost();
    }

    public class SimpleCoffee : ICoffee
    {
        public string GetDescription() => "Simple Coffee";
        public decimal GetCost() => 2.0m;
    }

    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;

        public CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }

        public virtual string GetDescription() => _coffee.GetDescription();
        public virtual decimal GetCost() => _coffee.GetCost();
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + ", Milk";
        public override decimal GetCost() => _coffee.GetCost() + 0.5m;
    }

    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + ", Sugar";
        public override decimal GetCost() => _coffee.GetCost() + 0.25m;
    }

    public class CaramelDecorator : CoffeeDecorator
    {
        public CaramelDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + ", Caramel";
        public override decimal GetCost() => _coffee.GetCost() + 0.75m;
    }
}
