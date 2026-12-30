using PriceTag.Api;

namespace PriceTag.Tests;

public class BulkPriceTests
{
    [Theory]
    [InlineData(1, 12)]
    [InlineData(9, 108)]
    [InlineData(10, 114)]
    [InlineData(49, 558.60)]
    [InlineData(50, 528)]
    public void Discount_changes_at_10_and_50_pieces(int quantity, decimal expected)
    {
        Assert.Equal(expected, BulkPrice.Gross(10, quantity));
    }

    [Fact]
    public void Total_is_rounded_once_and_not_per_piece()
    {
        // 3 x 23.988 = 71.964. Rounding each piece first would give 71.97.
        Assert.Equal(71.96m, BulkPrice.Gross(19.99m, 3));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Quantity_below_1_is_rejected(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BulkPrice.Gross(10, quantity));
    }
}
