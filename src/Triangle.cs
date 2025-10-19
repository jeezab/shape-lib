using System;

namespace Shapes;

public sealed class Triangle : IShape
{
    public double A { get; }
    public double B { get; }
    public double C { get; }

    public Triangle(double a, double b, double c)
    {
        A = EnsurePositive(a, nameof(a));
        B = EnsurePositive(b, nameof(b));
        C = EnsurePositive(c, nameof(c));

        if (IsBrokenTriangle(A, B, C))
            throw new ArgumentException("Error: broken triangle");
    }

    public double Area()
    {
        var p = (A + B + C) / 2.0;
        var areaSquared = p * (p - A) * (p - B) * (p - C);
        return Math.Sqrt(areaSquared);
    }

    /// <summary>Check for a right angle</summary>
    public bool IsRightAngled(double tolerance = 1e-9)
    {
        var sides = new[] { A, B, C };
        Array.Sort(sides);
        var a = sides[0];
        var b = sides[1];
        var c = sides[2];

        var cathSquared = a * a + b * b;
        var hypoSquared = c * c;

        return Math.Abs(cathSquared - hypoSquared)
               <= tolerance * Math.Max(1.0, Math.Max(cathSquared, hypoSquared));
    }

    private static double EnsurePositive(double v, string name) =>
        v > 0 ? v : throw new ArgumentOutOfRangeException(name, "Error: Side < 0");

    private static bool IsBrokenTriangle(double a, double b, double c)
    {
        var sides = new[] { a, b, c };
        Array.Sort(sides);
        var x = sides[0]; var y = sides[1]; var z = sides[2];

        if (x + y < z) return true;

        const double tol = 1e-9;
        var nearlyEqual = Math.Abs((x + y) - z) <= tol * Math.Max(1.0, Math.Max(x + y, z));
        return nearlyEqual;
    }
}
