namespace DesignPattern.Behavioral.Mediator
{
    /// <summary>
    /// Mediator Pattern - Defines an object that encapsulates how a set of objects interact.
    /// </summary>
    public interface IMediator
    {
        void RegisterColleague(IColleague colleague);
        void Send(string message, IColleague sender);
    }

    public interface IColleague
    {
        void Send(string message);
        void Receive(string message);
    }

    public class Mediator : IMediator
    {
        private List<IColleague> _colleagues = new List<IColleague>();

        public void RegisterColleague(IColleague colleague)
        {
            _colleagues.Add(colleague);
        }

        public void Send(string message, IColleague sender)
        {
            foreach (var colleague in _colleagues)
            {
                if (colleague != sender)
                {
                    colleague.Receive(message);
                }
            }
        }
    }

    public class ConcreteColleague : IColleague
    {
        private string _name;
        private IMediator _mediator;

        public ConcreteColleague(string name, IMediator mediator)
        {
            _name = name;
            _mediator = mediator;
            _mediator.RegisterColleague(this);
        }

        public void Send(string message)
        {
            Console.WriteLine($"{_name}: Sending '{message}'");
            _mediator.Send(message, this);
        }

        public void Receive(string message)
        {
            Console.WriteLine($"{_name}: Received '{message}'");
        }
    }

    // Chat Room example
    public interface IChatRoom
    {
        void SendMessage(string message, User sender);
        void RegisterUser(User user);
    }

    public class ChatRoom : IChatRoom
    {
        private Dictionary<string, User> _users = new Dictionary<string, User>();

        public void RegisterUser(User user)
        {
            _users[user.Name] = user;
            user.ChatRoom = this;
            Console.WriteLine($"{user.Name} joined the chat room");
        }

        public void SendMessage(string message, User sender)
        {
            foreach (var user in _users.Values)
            {
                if (user != sender)
                {
                    user.Receive(sender.Name, message);
                }
            }
        }
    }

    public class User
    {
        public string Name { get; set; }
        public IChatRoom ChatRoom { get; set; }

        public User(string name)
        {
            Name = name;
        }

        public void Send(string message)
        {
            ChatRoom.SendMessage(message, this);
        }

        public void Receive(string senderName, string message)
        {
            Console.WriteLine($"{Name} received message from {senderName}: {message}");
        }
    }
}
