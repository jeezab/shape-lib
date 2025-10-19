using System;
using Xunit;
using Shapes;

public class CircleTests
{
	[Fact]
	public void Area_ForRadius2_IsPiTimes4()
	{
		  var circle = new Circle(2);
		  Assert.Equal(Math.PI * 4, circle.Area(), precision: 10);
	}

	[Theory]
	[InlineData(0)]
	public void Ctor_InvalidRadius_Throws(double r)
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => new Circle(r));
	}
}
