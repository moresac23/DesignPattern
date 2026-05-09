namespace DesignPattern.Structural.Composite
{
    /// <summary>
    /// Composite Pattern - Composes objects into tree structures to represent part-whole hierarchies.
    /// </summary>
    public abstract class Component
    {
        public abstract void Display(int depth);
    }

    public class Leaf : Component
    {
        private string _name;

        public Leaf(string name)
        {
            _name = name;
        }

        public override void Display(int depth)
        {
            Console.WriteLine(new string('-', depth) + _name);
        }
    }

    public class Composite : Component
    {
        private string _name;
        private List<Component> _children = new List<Component>();

        public Composite(string name)
        {
            _name = name;
        }

        public void Add(Component component)
        {
            _children.Add(component);
        }

        public void Remove(Component component)
        {
            _children.Remove(component);
        }

        public override void Display(int depth)
        {
            Console.WriteLine(new string('-', depth) + _name);
            foreach (var child in _children)
            {
                child.Display(depth + 2);
            }
        }
    }

    // File System Example
    public abstract class FileSystemComponent
    {
        public abstract long GetSize();
        public abstract void Display(string indent);
    }

    public class File : FileSystemComponent
    {
        private string _name;
        private long _size;

        public File(string name, long size)
        {
            _name = name;
            _size = size;
        }

        public override long GetSize() => _size;

        public override void Display(string indent)
        {
            Console.WriteLine($"{indent}File: {_name} ({_size} bytes)");
        }
    }

    public class Directory : FileSystemComponent
    {
        private string _name;
        private List<FileSystemComponent> _contents = new List<FileSystemComponent>();

        public Directory(string name)
        {
            _name = name;
        }

        public void Add(FileSystemComponent component)
        {
            _contents.Add(component);
        }

        public override long GetSize()
        {
            return _contents.Sum(c => c.GetSize());
        }

        public override void Display(string indent)
        {
            Console.WriteLine($"{indent}Directory: {_name}");
            foreach (var component in _contents)
            {
                component.Display(indent + "  ");
            }
        }
    }
}
