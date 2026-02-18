using CdbInvestment.Domain;

namespace CdbInvestment.Tests;

public class CdbCalculatorTests
{
    private readonly CdbCalculator _calculator = new(new CdbTaxRateProvider());

    [Fact]
    public void CalculateGross_ShouldApplyCompoundInterestMonthByMonth()
    {
        var gross = _calculator.CalculateGross(1000m, 2);

        Assert.Equal(1019.5344784m, gross);
    }

    [Theory]
    [InlineData(2, 0.225)]
    [InlineData(6, 0.225)]
    [InlineData(7, 0.20)]
    [InlineData(12, 0.20)]
    [InlineData(13, 0.175)]
    [InlineData(24, 0.175)]
    [InlineData(25, 0.15)]
    public void GetTaxRate_ShouldReturnExpectedRateByRange(int months, decimal expected)
    {
        var taxRate = _calculator.GetTaxRate(months);

        Assert.Equal(expected, taxRate);
    }

    [Fact]
    public void GetTaxRate_ShouldThrow_WhenMonthsIsOneOrLower()
    {
        Assert.Throws<ArgumentException>(() => _calculator.GetTaxRate(1));
        Assert.Throws<ArgumentException>(() => _calculator.GetTaxRate(0));
    }

    [Fact]
    public void CalculateNet_ShouldApplyTaxOverEarningsOnly()
    {
        var net = _calculator.CalculateNet(1000m, 1019.5344784m, 2);

        Assert.Equal(1015.13922076m, net);
    }

    [Fact]
    public void Calculate_ShouldReturnConsistentGrossAndNet()
    {
        var result = _calculator.Calculate(1000m, 12);

        Assert.Equal(1123.0820949653057631841036240m, result.GrossValue);
        Assert.Equal(1098.4656759722446105472828992m, result.NetValue);
        Assert.Equal(0.20m, result.TaxRate);
        Assert.Equal(24.6164189930611526368207248m, result.TaxValue);
    }

    [Fact]
    public void CalculateGross_ShouldThrow_WhenInitialValueIsZeroOrNegative()
    {
        Assert.Throws<ArgumentException>(() => _calculator.CalculateGross(0m, 2));
        Assert.Throws<ArgumentException>(() => _calculator.CalculateGross(-1m, 2));
    }

    [Fact]
    public void CalculateGross_ShouldThrow_WhenMonthsIsOneOrLower()
    {
        Assert.Throws<ArgumentException>(() => _calculator.CalculateGross(1000m, 1));
        Assert.Throws<ArgumentException>(() => _calculator.CalculateGross(1000m, 0));
    }

    [Fact]
    public void CalculateNet_ShouldThrow_WhenGrossValueIsLowerThanInitialValue()
    {
        Assert.Throws<ArgumentException>(() => _calculator.CalculateNet(1000m, 900m, 3));
    }

    [Fact]
    public void Calculate_ShouldRecalculateFromScratch_WhenMonthsChanges()
    {
        var resultFor12Months = _calculator.Calculate(1000m, 12);
        var resultFor24Months = _calculator.Calculate(1000m, 24);
        var resultFor12MonthsAgain = _calculator.Calculate(1000m, 12);

        Assert.Equal(resultFor12Months.GrossValue, resultFor12MonthsAgain.GrossValue);
        Assert.Equal(resultFor12Months.NetValue, resultFor12MonthsAgain.NetValue);
        Assert.True(resultFor24Months.GrossValue > resultFor12Months.GrossValue);
    }

    [Fact]
    public void Calculate_ShouldHandleLargeValues_WithoutLosingBusinessRule()
    {
        var result = _calculator.Calculate(1_000_000_000m, 120);

        Assert.True(result.GrossValue > 1_000_000_000m);
        Assert.True(result.NetValue < result.GrossValue);
        Assert.Equal(0.15m, result.TaxRate);
    }
}
