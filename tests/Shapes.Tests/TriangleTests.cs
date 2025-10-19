using System;
using Xunit;
using Shapes;

public class TriangleTests
{
    [Fact]
    public void Area_Classic345_IsSix()
    {
        var t = new Triangle(3, 4, 5);
        Assert.Equal(6.0, t.Area(), precision: 10);
    }

    [Fact]
    public void IsRightAngled_345_True()
    {
        var t = new Triangle(3, 4, 5);
        Assert.True(t.IsRightAngled());
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(1, 1, 3)]
    public void Ctor_Invalid_Throws(double a, double b, double c)
    {
        Assert.Throws<ArgumentException>(() => new Triangle(a, b, c));
    }
}

