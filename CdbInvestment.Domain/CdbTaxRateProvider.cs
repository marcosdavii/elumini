namespace CdbInvestment.Domain;

public sealed class CdbTaxRateProvider : ITaxRateProvider
{
    public decimal GetRate(int months)
    {
        if (months <= 6)
        {
            return 0.225m;
        }

        if (months <= 12)
        {
            return 0.20m;
        }

        if (months <= 24)
        {
            return 0.175m;
        }

        return 0.15m;
    }
}
