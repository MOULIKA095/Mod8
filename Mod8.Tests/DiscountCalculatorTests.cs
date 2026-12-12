using Xunit;
using ShoppingApp;

namespace Mod8.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Fact]
    public void CalculateFinalPrice_WithTenPercentDiscount_ReturnsNineHundred()
    {
        var result = _calculator.CalculateFinalPrice(1000m, 10m);

        Assert.Equal(900m, result);
    }

    [Fact]
    public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
    {
        var result = _calculator.CalculateFinalPrice(1000m, 0m);

        Assert.Equal(1000m, result);
    }

    [Fact]
    public void CalculateFinalPrice_WithDiscountGreaterThanOneHundred_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            _calculator.CalculateFinalPrice(1000m, 120m));

        Assert.Equal("Discount must be between 0 and 100.", exception.Message);
    }

    [Fact]
    public void CalculateFinalPrice_WithNegativeOriginalPrice_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            _calculator.CalculateFinalPrice(-1m, 10m));

        Assert.Equal("Price cannot be negative.", exception.Message);
    }
}
