using System;

namespace Shapes;

public sealed class Circle : IShape
{
    public double Radius { get; }

    public Circle(double radius)
    {
        if (radius <= 0)
            throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be > 0.");
        Radius = radius;
    }

    public double Area() => Math.PI * Radius * Radius;
}
