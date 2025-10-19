using Xunit;
using Shapes;
using System;

public class CalculatorTests
{
    [Fact]
    public void Calculate_WorksViaInterface()
    {
        IShape s1 = new Circle(40);
        IShape s2 = new Triangle(3, 4, 5);

        var a1 = AreaCalc.Calculate(s1);
        var a2 = AreaCalc.Calculate(s2);

        Assert.Equal(Math.PI * 1600, a1, 9);
        Assert.Equal(6.0, a2, 9);
    }
}

