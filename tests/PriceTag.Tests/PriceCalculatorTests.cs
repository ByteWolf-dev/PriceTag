using PriceTag.Api;

namespace PriceTag.Tests;

public class PriceCalculatorTests
{
    [Theory]
    [InlineData(10, 0, 12)]
    [InlineData(19.99, 0, 23.99)]
    [InlineData(100, 25, 90)]
    [InlineData(100, 100, 0)]
    [InlineData(0.25, 5, 0.29)] // exactly 0.285: half a cent rounds up
    public void Gross_adds_vat_after_discount(decimal net, int discount, decimal expected)
    {
        Assert.Equal(expected, PriceCalculator.Gross(net, discount));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public void Gross_rejects_impossible_values(decimal net, int discount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PriceCalculator.Gross(net, discount));
    }
}
