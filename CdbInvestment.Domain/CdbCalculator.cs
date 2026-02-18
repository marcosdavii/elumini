namespace CdbInvestment.Domain;

public sealed class CdbCalculator : ICdbCalculator
{
    private const decimal Cdi = 0.009m;
    private const decimal Tb = 1.08m;
    private const decimal MonthlyFactor = 1 + (Cdi * Tb);
    private readonly ITaxRateProvider _taxRateProvider;

    public CdbCalculator(ITaxRateProvider taxRateProvider)
    {
        _taxRateProvider = taxRateProvider;
    }

    public InvestmentResult Calculate(decimal initialValue, int months)
    {
        var grossValue = CalculateGross(initialValue, months);
        var taxRate = GetTaxRate(months);
        var taxValue = (grossValue - initialValue) * taxRate;
        var netValue = grossValue - taxValue;

        return new InvestmentResult
        {
            GrossValue = grossValue,
            NetValue = netValue,
            TaxRate = taxRate,
            TaxValue = taxValue
        };
    }

    public decimal CalculateGross(decimal initialValue, int months)
    {
        ValidateInitialValue(initialValue);
        ValidateMonths(months);

        var current = initialValue;
        for (var month = 0; month < months; month++)
        {
            current *= MonthlyFactor;
        }

        return current;
    }

    public decimal GetTaxRate(int months)
    {
        ValidateMonths(months);
        return _taxRateProvider.GetRate(months);
    }

    public decimal CalculateNet(decimal initialValue, decimal grossValue, int months)
    {
        ValidateInitialValue(initialValue);
        ValidateMonths(months);

        if (grossValue < initialValue)
        {
            throw new ArgumentException("Gross value cannot be lower than initial value.", nameof(grossValue));
        }

        var taxRate = GetTaxRate(months);
        var taxValue = (grossValue - initialValue) * taxRate;
        return grossValue - taxValue;
    }

    private static void ValidateInitialValue(decimal initialValue)
    {
        if (initialValue <= 0)
        {
            throw new ArgumentException("Initial value must be greater than zero.", nameof(initialValue));
        }
    }

    private static void ValidateMonths(int months)
    {
        if (months <= 1)
        {
            throw new ArgumentException("Months must be greater than one.", nameof(months));
        }
    }
}
