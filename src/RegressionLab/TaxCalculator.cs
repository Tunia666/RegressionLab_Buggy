namespace RegressionLab;

public static class TaxCalculator
{
    public static decimal ComputeAnnualTax(decimal income)
    {
        if (income <= 0) return 0;

        decimal tax = 0;

        if (income > 100000m)
        {
            tax += (income - 100000m) * 0.30m;
            income = 100000m;
        }

        if (income > 50000m)
        {
            tax += (income - 50000m) * 0.20m;
            income = 50000m;
        }

        if (income > 10000m)
        {
            tax += (income - 10000m) * 0.10m;
        }

        return Math.Min(tax, 25000m);
    }

}
