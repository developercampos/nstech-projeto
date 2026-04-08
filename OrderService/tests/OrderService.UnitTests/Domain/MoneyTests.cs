using OrderService.Domain.ValueObjects;

namespace OrderService.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Money_WithValidAmount_ShouldCreate()
    {
        var money = new Money(99.99m, "BRL");
        Assert.Equal(99.99m, money.Amount);
        Assert.Equal("BRL", money.Currency);
    }

    [Fact]
    public void Money_WithNegativeAmount_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => new Money(-1m));
    }

    [Fact]
    public void Money_Add_ShouldSumAmounts()
    {
        var a = new Money(100m);
        var b = new Money(50m);
        Assert.Equal(150m, a.Add(b).Amount);
    }

    [Fact]
    public void Money_Multiply_ShouldMultiplyAmount()
    {
        var money = new Money(25m);
        Assert.Equal(75m, money.Multiply(3).Amount);
    }

    [Fact]
    public void Money_AddDifferentCurrencies_ShouldThrow()
    {
        var brl = new Money(100m, "BRL");
        var usd = new Money(100m, "USD");
        Assert.Throws<InvalidOperationException>(() => brl.Add(usd));
    }

    [Fact]
    public void Money_ShouldBeEqualWhenSameAmountAndCurrency()
    {
        var a = new Money(100m, "BRL");
        var b = new Money(100m, "BRL");
        Assert.Equal(a, b);
    }
}
