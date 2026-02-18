namespace CdbInvestment.Domain;

public interface ITaxRateProvider
{
    decimal GetRate(int months);
}
