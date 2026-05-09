namespace DesignPattern.Behavioral.State
{
    /// <summary>
    /// State Pattern - Allows an object to alter its behavior when its internal state changes.
    /// </summary>
    public interface IState
    {
        void Handle(Context context);
    }

    public class ConcreteStateA : IState
    {
        public void Handle(Context context)
        {
            Console.WriteLine("ConcreteStateA: Handling request. Changing state to B.");
            context.State = new ConcreteStateB();
        }
    }

    public class ConcreteStateB : IState
    {
        public void Handle(Context context)
        {
            Console.WriteLine("ConcreteStateB: Handling request. Changing state to A.");
            context.State = new ConcreteStateA();
        }
    }

    public class Context
    {
        public IState State { get; set; }

        public Context(IState state)
        {
            State = state;
        }

        public void Request()
        {
            State.Handle(this);
        }
    }

    // Traffic Light example
    public interface ITrafficLightState
    {
        void Next(TrafficLight light);
        void Previous(TrafficLight light);
        void Display();
    }

    public class RedLight : ITrafficLightState
    {
        public void Next(TrafficLight light)
        {
            light.State = new GreenLight();
        }

        public void Previous(TrafficLight light)
        {
            light.State = new YellowLight();
        }

        public void Display()
        {
            Console.WriteLine("Traffic Light: RED - Stop");
        }
    }

    public class YellowLight : ITrafficLightState
    {
        public void Next(TrafficLight light)
        {
            light.State = new RedLight();
        }

        public void Previous(TrafficLight light)
        {
            light.State = new GreenLight();
        }

        public void Display()
        {
            Console.WriteLine("Traffic Light: YELLOW - Caution");
        }
    }

    public class GreenLight : ITrafficLightState
    {
        public void Next(TrafficLight light)
        {
            light.State = new YellowLight();
        }

        public void Previous(TrafficLight light)
        {
            light.State = new RedLight();
        }

        public void Display()
        {
            Console.WriteLine("Traffic Light: GREEN - Go");
        }
    }

    public class TrafficLight
    {
        public ITrafficLightState State { get; set; }

        public TrafficLight()
        {
            State = new RedLight();
        }

        public void ChangeToNext()
        {
            State.Next(this);
        }

        public void ChangeToPrevious()
        {
            State.Previous(this);
        }

        public void Display()
        {
            State.Display();
        }
    }
}
