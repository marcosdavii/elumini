using System.ComponentModel.DataAnnotations;

namespace CdbInvestment.Api.Contracts;

public sealed class CalculateCdbRequest
{
    [Range(0.01, double.MaxValue)]
    public decimal InitialValue { get; init; }

    [Range(2, int.MaxValue)]
    public int Months { get; init; }
}
