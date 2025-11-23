namespace RegressionLab;

public static class PriceCalculator
{
    public static decimal CalculateFinal(decimal netPrice, decimal vatRate, decimal discountPercent)
    {
        decimal discounted = netPrice * (1 - discountPercent / 100m);
        decimal withVat = discounted * (1 + vatRate);
        return Math.Round(withVat, 2, MidpointRounding.AwayFromZero);
    }

}
