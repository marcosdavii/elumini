namespace CdbInvestment.Api.Contracts;

public sealed class CalculateCdbResponse
{
    public decimal GrossValue { get; init; }

    public decimal NetValue { get; init; }

    public decimal TaxRate { get; init; }

    public decimal TaxValue { get; init; }
}
