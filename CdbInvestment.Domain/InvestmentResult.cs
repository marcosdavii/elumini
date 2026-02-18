namespace CdbInvestment.Domain;

public sealed class InvestmentResult
{
    public decimal GrossValue { get; init; }

    public decimal NetValue { get; init; }

    public decimal TaxRate { get; init; }

    public decimal TaxValue { get; init; }
}
