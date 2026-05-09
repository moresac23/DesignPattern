namespace DesignPattern.Behavioral.Iterator
{
    /// <summary>
    /// Iterator Pattern - Provides a way to access elements of a collection sequentially without exposing its structure.
    /// </summary>
    public interface IIterator<T>
    {
        bool HasNext();
        T Next();
    }

    public interface ICollection<T>
    {
        IIterator<T> CreateIterator();
    }

    public class ConcreteIterator<T> : IIterator<T>
    {
        private List<T> _items;
        private int _index = 0;

        public ConcreteIterator(List<T> items)
        {
            _items = items;
        }

        public bool HasNext()
        {
            return _index < _items.Count;
        }

        public T Next()
        {
            if (HasNext())
            {
                return _items[_index++];
            }
            throw new InvalidOperationException("No more items");
        }
    }

    public class ConcreteCollection<T> : ICollection<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public IIterator<T> CreateIterator()
        {
            return new ConcreteIterator<T>(_items);
        }
    }

    // Repository with Iterator pattern
    public class Repository<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public IEnumerator<T> GetIterator()
        {
            return _items.GetEnumerator();
        }

        public int Count => _items.Count;
    }

    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }
}
