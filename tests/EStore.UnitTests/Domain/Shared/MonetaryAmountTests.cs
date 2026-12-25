using System.Globalization;

using EStore.ApiService.Domain.Shared.Enums;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.ApiService.Domain.Shared.ValueObjects;

namespace EStore.UnitTests.Domain.Shared;

public sealed class MonetaryAmountTests
{
    private const decimal MaxAmount = 99_999_999_999.99m; // 13 digits precision

    [Fact]
    public void Constructor_SetsAmountAndCurrency()
    {
        // Act
        var amount = new MonetaryAmount(12.34m, Currency.USD);

        // Assert
        Assert.Equal(12.34m, amount.Amount);
        Assert.Equal(Currency.USD, amount.Currency);
    }

    [Fact]
    public void Constructor_RoundsToScaleUsingToEven()
    {
        // Act
        var roundsDown = new MonetaryAmount(1.225m, Currency.EUR);
        var roundsUp = new MonetaryAmount(1.235m, Currency.EUR);

        // Assert
        Assert.Equal(1.22m, roundsDown.Amount);
        Assert.Equal(1.24m, roundsUp.Amount);
    }

    [Fact]
    public void Constructor_AcceptsAmountsAtPrecisionBoundary()
    {
        // Act
        var maximum = new MonetaryAmount(MaxAmount, Currency.USD);
        var minimum = new MonetaryAmount(-MaxAmount, Currency.USD);

        // Assert
        Assert.Equal(MaxAmount, maximum.Amount);
        Assert.Equal(-MaxAmount, minimum.Amount);
    }

    [Fact]
    public void Constructor_ThrowsWhenAmountExceedsPrecisionRange()
    {
        // Act & Assert
        var aboveMaximum = Assert.Throws<DomainException>(
            () => new MonetaryAmount(MaxAmount + 0.01m, Currency.USD));
        var belowMinimum = Assert.Throws<DomainException>(
            () => new MonetaryAmount(-MaxAmount - 0.01m, Currency.USD));

        Assert.Equal(MonetaryAmountErrorCodes.InvalidAmount, aboveMaximum.ErrorCode);
        Assert.Equal(MonetaryAmountErrorCodes.InvalidAmount, belowMinimum.ErrorCode);
    }

    [Fact]
    public void Constructor_RoundsAmountBeforeCheckingPrecisionRange()
    {
        // Act & Assert
        var roundsToMaximum = new MonetaryAmount(MaxAmount + 0.004m, Currency.USD);
        var roundsAboveMaximum = Assert.Throws<DomainException>(
            () => new MonetaryAmount(MaxAmount + 0.005m, Currency.USD));

        Assert.Equal(MaxAmount, roundsToMaximum.Amount);
        Assert.Equal(MonetaryAmountErrorCodes.InvalidAmount, roundsAboveMaximum.ErrorCode);
    }

    [Theory]
    [InlineData(default(Currency))]
    [InlineData((Currency)999)]
    public void Constructor_ThrowsWhenCurrencyIsUndefined(Currency currency)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => new MonetaryAmount(1m, currency));

        Assert.Equal(MonetaryAmountErrorCodes.InvalidCurrency, exception.ErrorCode);
    }

    [Fact]
    public void Zero_ReturnsZeroInRequestedCurrency()
    {
        // Act
        var amount = MonetaryAmount.Zero(Currency.GBP);

        // Assert
        Assert.Equal(0m, amount.Amount);
        Assert.Equal(Currency.GBP, amount.Currency);
    }

    [Fact]
    public void Add_ReturnsSumWithSameCurrency()
    {
        // Arrange & Act
        var result = new MonetaryAmount(12.34m, Currency.USD)
            .Add(new MonetaryAmount(5.66m, Currency.USD));

        // Assert
        Assert.Equal(18.00m, result.Amount);
        Assert.Equal(Currency.USD, result.Currency);
    }

    [Fact]
    public void Subtract_ReturnsDifferenceWithSameCurrency()
    {
        // Arrange & Act
        var result = new MonetaryAmount(12.34m, Currency.USD)
            .Subtract(new MonetaryAmount(5.66m, Currency.USD));

        // Assert
        Assert.Equal(6.68m, result.Amount);
        Assert.Equal(Currency.USD, result.Currency);
    }

    [Fact]
    public void Add_ThrowsWhenCurrenciesDiffer()
    {
        // Arrange
        var amount = new MonetaryAmount(1m, Currency.USD);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(
            () => amount.Add(new MonetaryAmount(1m, Currency.EUR)));

        Assert.Equal(MonetaryAmountErrorCodes.CurrencyConflict, exception.ErrorCode);
    }

    [Fact]
    public void Subtract_ThrowsWhenCurrenciesDiffer()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        var exception = Assert.Throws<DomainException>(
            () => amount.Subtract(new MonetaryAmount(1m, Currency.EUR)));

        Assert.Equal(MonetaryAmountErrorCodes.CurrencyConflict, exception.ErrorCode);
    }

    [Fact]
    public void Add_ThrowsWhenOtherIsNull()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        Assert.Throws<ArgumentNullException>(() => amount.Add(null!));
    }

    [Fact]
    public void Subtract_ThrowsWhenOtherIsNull()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        Assert.Throws<ArgumentNullException>(() => amount.Subtract(null!));
    }

    [Fact]
    public void Add_ThrowsWhenResultExceedsPrecisionRange()
    {
        var max = new MonetaryAmount(MaxAmount, Currency.USD);
        var cent = new MonetaryAmount(0.01m, Currency.USD);

        var exception = Assert.Throws<DomainException>(() => max.Add(cent));

        Assert.Equal(MonetaryAmountErrorCodes.InvalidAmount, exception.ErrorCode);
    }

    [Fact]
    public void Subtract_ThrowsWhenResultExceedsPrecisionRange()
    {
        var min = new MonetaryAmount(-MaxAmount, Currency.USD);
        var cent = new MonetaryAmount(0.01m, Currency.USD);

        var exception = Assert.Throws<DomainException>(() => min.Subtract(cent));

        Assert.Equal(MonetaryAmountErrorCodes.InvalidAmount, exception.ErrorCode);
    }

    [Fact]
    public void CompareTo_ComparesAmountsInSameCurrency()
    {
        var lower = new MonetaryAmount(1m, Currency.USD);
        var same = new MonetaryAmount(1m, Currency.USD);
        var higher = new MonetaryAmount(2m, Currency.USD);

        Assert.True(lower.CompareTo(higher) < 0);
        Assert.Equal(0, lower.CompareTo(same));
        Assert.True(higher.CompareTo(lower) > 0);
    }

    [Fact]
    public void CompareTo_ReturnsOneWhenOtherIsNull()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        Assert.Equal(1, amount.CompareTo(null));
    }

    [Fact]
    public void CompareTo_ThrowsWhenCurrenciesDiffer()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        var exception = Assert.Throws<DomainException>(
            () => amount.CompareTo(new MonetaryAmount(1m, Currency.EUR)));

        Assert.Equal(MonetaryAmountErrorCodes.CurrencyConflict, exception.ErrorCode);
    }

    [Fact]
    public void ToString_FormatsAmountAndCurrency()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var amount = new MonetaryAmount(12.34m, Currency.USD);

            Assert.Equal("12.34 USD", amount.ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public void ComparisonOperators_CompareAmountsInSameCurrency()
    {
        var lower = new MonetaryAmount(1m, Currency.USD);
        var same = new MonetaryAmount(1m, Currency.USD);
        var higher = new MonetaryAmount(2m, Currency.USD);

        Assert.True(lower < higher);
        Assert.True(higher > lower);
        Assert.False(same < lower);
        Assert.False(same > lower);
        Assert.True(same <= lower);
        Assert.True(same >= lower);
    }

    [Fact]
    public void Equality_NormalizesTrailingZeros()
    {
        var left = new MonetaryAmount(1.0m, Currency.USD);
        var right = new MonetaryAmount(1.00m, Currency.USD);

        Assert.Equal(left, right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void ComparisonOperators_ThrowWhenEitherOperandIsNull()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        Assert.Throws<ArgumentNullException>(() => null! < amount);
        Assert.Throws<ArgumentNullException>(() => amount < null!);
        Assert.Throws<ArgumentNullException>(() => null! > amount);
        Assert.Throws<ArgumentNullException>(() => amount > null!);
        Assert.Throws<ArgumentNullException>(() => null! <= amount);
        Assert.Throws<ArgumentNullException>(() => amount <= null!);
        Assert.Throws<ArgumentNullException>(() => null! >= amount);
        Assert.Throws<ArgumentNullException>(() => amount >= null!);
    }

    [Fact]
    public void ArithmeticOperators_UseAmountOperations()
    {
        var left = new MonetaryAmount(5m, Currency.USD);
        var right = new MonetaryAmount(2m, Currency.USD);

        Assert.Equal(7m, (left + right).Amount);
        Assert.Equal(3m, (left - right).Amount);
    }

    [Fact]
    public void ArithmeticOperators_ThrowWhenEitherOperandIsNull()
    {
        var amount = new MonetaryAmount(1m, Currency.USD);

        Assert.Throws<ArgumentNullException>(() => null! + amount);
        Assert.Throws<ArgumentNullException>(() => amount + null!);
        Assert.Throws<ArgumentNullException>(() => null! - amount);
        Assert.Throws<ArgumentNullException>(() => amount - null!);
    }
}
