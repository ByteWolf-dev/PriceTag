namespace PriceTag.Api;

public static class BulkPrice
{
    public static decimal Gross(decimal net, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        var discountPercent = quantity switch
        {
            >= 50 => 12,
            >= 10 => 5,
            _ => 0
        };

        return PriceCalculator.Gross(net * quantity, discountPercent);
    }
}
