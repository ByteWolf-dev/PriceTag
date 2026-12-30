namespace PriceTag.Api;

public static class PriceCalculator
{
    public const decimal Vat = 0.20m;

    public static decimal Gross(decimal net, int discountPercent = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(net);
        ArgumentOutOfRangeException.ThrowIfNegative(discountPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(discountPercent, 100);

        var discounted = net * (100 - discountPercent) / 100;
        return Math.Round(discounted * (1 + Vat), 2, MidpointRounding.AwayFromZero);
    }
}
