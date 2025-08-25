using System.Runtime.CompilerServices;
using figuras.Entities.Enum;

namespace figuras.Entities
{
    abstract class Shape
    {
        public Color Color { get; set; }

        public Shape(Color color)
        {
            Color = color;
        }

        public abstract double Area();
    }
}
