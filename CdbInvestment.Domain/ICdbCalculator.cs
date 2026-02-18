namespace CdbInvestment.Domain;

public interface ICdbCalculator
{
    InvestmentResult Calculate(decimal initialValue, int months);

    decimal CalculateGross(decimal initialValue, int months);

    decimal GetTaxRate(int months);

    decimal CalculateNet(decimal initialValue, decimal grossValue, int months);
}
