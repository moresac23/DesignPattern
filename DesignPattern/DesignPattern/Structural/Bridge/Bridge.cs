namespace DesignPattern.Structural.Bridge
{
    /// <summary>
    /// Bridge Pattern - Decouples an abstraction from its implementation.
    /// </summary>
    public interface IRenderer
    {
        void RenderCircle(float radius);
    }

    public class VectorRenderer : IRenderer
    {
        public void RenderCircle(float radius)
        {
            Console.WriteLine($"Vector rendering circle with radius {radius}");
        }
    }

    public class RasterRenderer : IRenderer
    {
        public void RenderCircle(float radius)
        {
            Console.WriteLine($"Raster rendering circle with radius {radius}");
        }
    }

    public abstract class Shape
    {
        protected IRenderer _renderer;

        public Shape(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public abstract void Draw();
    }

    public class Circle : Shape
    {
        private float _radius;

        public Circle(IRenderer renderer, float radius) : base(renderer)
        {
            _radius = radius;
        }

        public override void Draw()
        {
            _renderer.RenderCircle(_radius);
        }
    }

    public class Rectangle : Shape
    {
        private float _width, _height;

        public Rectangle(IRenderer renderer, float width, float height) : base(renderer)
        {
            _width = width;
            _height = height;
        }

        public override void Draw()
        {
            Console.WriteLine($"Drawing rectangle {_width}x{_height} with {_renderer.GetType().Name}");
        }
    }
}
