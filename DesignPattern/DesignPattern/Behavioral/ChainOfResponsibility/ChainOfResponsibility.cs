namespace DesignPattern.Behavioral.ChainOfResponsibility
{
    /// <summary>
    /// Chain of Responsibility Pattern - Avoids coupling sender/receiver by passing requests along a chain of handlers.
    /// </summary>
    public abstract class Handler
    {
        protected Handler _nextHandler;

        public void SetNext(Handler next)
        {
            _nextHandler = next;
        }

        public abstract void Handle(Request request);
    }

    public class Request
    {
        public string Message { get; set; }
        public int Level { get; set; }

        public Request(string message, int level)
        {
            Message = message;
            Level = level;
        }
    }

    public class ConcreteHandlerA : Handler
    {
        public override void Handle(Request request)
        {
            if (request.Level < 2)
            {
                Console.WriteLine($"ConcreteHandlerA: Handling {request.Message}");
            }
            else if (_nextHandler != null)
            {
                _nextHandler.Handle(request);
            }
        }
    }

    public class ConcreteHandlerB : Handler
    {
        public override void Handle(Request request)
        {
            if (request.Level >= 2 && request.Level < 4)
            {
                Console.WriteLine($"ConcreteHandlerB: Handling {request.Message}");
            }
            else if (_nextHandler != null)
            {
                _nextHandler.Handle(request);
            }
        }
    }

    public class ConcreteHandlerC : Handler
    {
        public override void Handle(Request request)
        {
            if (request.Level >= 4)
            {
                Console.WriteLine($"ConcreteHandlerC: Handling {request.Message}");
            }
            else if (_nextHandler != null)
            {
                _nextHandler.Handle(request);
            }
        }
    }

    // Logger example
    public abstract class Logger
    {
        protected Logger _nextLogger;
        protected int _logLevel;

        public void SetNext(Logger logger)
        {
            _nextLogger = logger;
        }

        public void Log(int level, string message)
        {
            if (_logLevel <= level)
            {
                Write(message);
            }

            if (_nextLogger != null)
            {
                _nextLogger.Log(level, message);
            }
        }

        protected abstract void Write(string message);
    }

    public class ConsoleLogger : Logger
    {
        public ConsoleLogger(int logLevel)
        {
            _logLevel = logLevel;
        }

        protected override void Write(string message)
        {
            Console.WriteLine($"Console: {message}");
        }
    }

    public class FileLogger : Logger
    {
        public FileLogger(int logLevel)
        {
            _logLevel = logLevel;
        }

        protected override void Write(string message)
        {
            Console.WriteLine($"File: Writing to file: {message}");
        }
    }

    public class ErrorLogger : Logger
    {
        public ErrorLogger(int logLevel)
        {
            _logLevel = logLevel;
        }

        protected override void Write(string message)
        {
            Console.WriteLine($"Error: {message}");
        }
    }
}
