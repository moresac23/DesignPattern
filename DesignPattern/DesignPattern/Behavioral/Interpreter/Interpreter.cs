namespace DesignPattern.Behavioral.Interpreter
{
    /// <summary>
    /// Interpreter Pattern - Defines a representation for a grammar and an interpreter to interpret sentences.
    /// </summary>
    public interface IExpression
    {
        int Interpret(Context context);
    }

    public class Context
    {
        public Dictionary<string, int> Variables { get; set; } = new Dictionary<string, int>();
    }

    public class NumberExpression : IExpression
    {
        private int _number;

        public NumberExpression(int number)
        {
            _number = number;
        }

        public int Interpret(Context context)
        {
            return _number;
        }
    }

    public class VariableExpression : IExpression
    {
        private string _variableName;

        public VariableExpression(string variableName)
        {
            _variableName = variableName;
        }

        public int Interpret(Context context)
        {
            return context.Variables[_variableName];
        }
    }

    public class AddExpression : IExpression
    {
        private IExpression _left;
        private IExpression _right;

        public AddExpression(IExpression left, IExpression right)
        {
            _left = left;
            _right = right;
        }

        public int Interpret(Context context)
        {
            return _left.Interpret(context) + _right.Interpret(context);
        }
    }

    public class SubtractExpression : IExpression
    {
        private IExpression _left;
        private IExpression _right;

        public SubtractExpression(IExpression left, IExpression right)
        {
            _left = left;
            _right = right;
        }

        public int Interpret(Context context)
        {
            return _left.Interpret(context) - _right.Interpret(context);
        }
    }

    public class MultiplyExpression : IExpression
    {
        private IExpression _left;
        private IExpression _right;

        public MultiplyExpression(IExpression left, IExpression right)
        {
            _left = left;
            _right = right;
        }

        public int Interpret(Context context)
        {
            return _left.Interpret(context) * _right.Interpret(context);
        }
    }

    public class DivideExpression : IExpression
    {
        private IExpression _left;
        private IExpression _right;

        public DivideExpression(IExpression left, IExpression right)
        {
            _left = left;
            _right = right;
        }

        public int Interpret(Context context)
        {
            int rightValue = _right.Interpret(context);
            if (rightValue == 0)
                throw new DivideByZeroException();
            return _left.Interpret(context) / rightValue;
        }
    }
}
