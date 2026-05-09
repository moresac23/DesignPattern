namespace DesignPattern.Structural.Flyweight
{
    /// <summary>
    /// Flyweight Pattern - Uses sharing to support large numbers of fine-grained objects efficiently.
    /// </summary>
    public interface IFlyweight
    {
        void Operation(int extrinsicState);
    }

    public class ConcreteFlyweight : IFlyweight
    {
        private string _intrinsicState;

        public ConcreteFlyweight(string intrinsicState)
        {
            _intrinsicState = intrinsicState;
        }

        public void Operation(int extrinsicState)
        {
            Console.WriteLine($"ConcreteFlyweight: Intrinsic={_intrinsicState}, Extrinsic={extrinsicState}");
        }
    }

    public class FlyweightFactory
    {
        private Dictionary<string, IFlyweight> _flyweights = new Dictionary<string, IFlyweight>();

        public IFlyweight GetFlyweight(string key)
        {
            if (!_flyweights.ContainsKey(key))
            {
                _flyweights[key] = new ConcreteFlyweight(key);
            }
            return _flyweights[key];
        }

        public int GetFlyweightCount()
        {
            return _flyweights.Count;
        }
    }

    // Tree example
    public class TreeType
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public string Texture { get; set; }

        public TreeType(string name, string color, string texture)
        {
            Name = name;
            Color = color;
            Texture = texture;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"Drawing {Name} tree at ({x}, {y}) - Color: {Color}");
        }
    }

    public class TreeTypeFactory
    {
        private Dictionary<string, TreeType> _treeTypes = new Dictionary<string, TreeType>();

        public TreeType GetTreeType(string name, string color, string texture)
        {
            string key = $"{name}-{color}-{texture}";
            if (!_treeTypes.ContainsKey(key))
            {
                _treeTypes[key] = new TreeType(name, color, texture);
            }
            return _treeTypes[key];
        }
    }

    public class Tree
    {
        private int _x;
        private int _y;
        private TreeType _type;

        public Tree(int x, int y, TreeType type)
        {
            _x = x;
            _y = y;
            _type = type;
        }

        public void Draw()
        {
            _type.Draw(_x, _y);
        }
    }

    public class Forest
    {
        private List<Tree> _trees = new List<Tree>();
        private TreeTypeFactory _treeFactory = new TreeTypeFactory();

        public void PlantTree(int x, int y, string name, string color, string texture)
        {
            TreeType type = _treeFactory.GetTreeType(name, color, texture);
            Tree tree = new Tree(x, y, type);
            _trees.Add(tree);
        }

        public void Draw()
        {
            foreach (var tree in _trees)
            {
                tree.Draw();
            }
        }
    }
}
