namespace Lab3.Bridge
{
    // Implementation interface
    public interface IRenderer
    {
        string RenderType { get; }
        void Render(string shapeName);
    }

    // Concrete implementations
    public class VectorRenderer : IRenderer
    {
        public string RenderType => "vector";
        public void Render(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as lines");
        }
    }

    public class RasterRenderer : IRenderer
    {
        public string RenderType => "raster";
        public void Render(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as pixels");
        }
    }

    // Abstraction
    public abstract class Shape
    {
        protected IRenderer _renderer;

        protected Shape(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public abstract void Draw();
        public abstract void Resize(double factor);
    }

    // Refined abstractions
    public class Circle : Shape
    {
        public double Radius { get; private set; }

        public Circle(IRenderer renderer, double radius) : base(renderer)
        {
            Radius = radius;
        }

        public override void Draw()
        {
            _renderer.Render($"Circle (radius={Radius})");
        }

        public override void Resize(double factor)
        {
            Radius *= factor;
        }
    }

    public class Square : Shape
    {
        public double Side { get; private set; }

        public Square(IRenderer renderer, double side) : base(renderer)
        {
            Side = side;
        }

        public override void Draw()
        {
            _renderer.Render($"Square (side={Side})");
        }

        public override void Resize(double factor)
        {
            Side *= factor;
        }
    }

    public class Triangle : Shape
    {
        public double Base { get; private set; }
        public double Height { get; private set; }

        public Triangle(IRenderer renderer, double baseLength, double height) : base(renderer)
        {
            Base = baseLength;
            Height = height;
        }

        public override void Draw()
        {
            _renderer.Render($"Triangle (base={Base}, height={Height})");
        }

        public override void Resize(double factor)
        {
            Base *= factor;
            Height *= factor;
        }
    }
}
