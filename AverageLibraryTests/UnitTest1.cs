using Xunit;
using AverageLibrary;

namespace AverageLibraryTests;

public class UnitTest1
{
    [Fact]
    public void AverageOfTwoNumbers_Test()
    {
        AverageCalculator calc = new();
        double expected = 15;
        double result = calc.Average(10, 20);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void AverageOfThreeNumbers_Test()
    {
        AverageCalculator calc = new();
        double expected = 20;
        double result = calc.Average(10, 20, 30);
        Assert.Equal(expected, result);
    }
}
