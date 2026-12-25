using EStore.ApiService.Domain.Shared.Enums;

namespace EStore.ApiService.Domain.Shared.ValueObjects;

/// <summary>
/// Represents a monetary amount with a specific currency.
/// </summary>
/// <remarks>
/// The <c>amount</c> is normalized to a fixed scale (2 d.p) using <see cref="MidpointRounding.ToEven"/> 
/// (banker's rounding) to ensure consistency in calculations and comparisons.
/// </remarks>
public sealed record MonetaryAmount : IComparable<MonetaryAmount>
{
    /// <summary>
    /// The maximum number of digits allowed in the monetary amount, including both the integer and fractional parts.
    /// </summary>
    public const int Precision = 13;

    /// <summary>
    /// The number of digits allowed after the decimal point in the monetary amount.
    /// </summary>
    public const int Scale = 2;

    private static readonly decimal MaxAmount = CalculateMaxAmount(Precision, Scale);

    public static MonetaryAmount Zero(Currency currency) => new(0m, currency);

    /// <summary>
    /// Initializes a new instance of a <see cref="MonetaryAmount"/>.
    /// </summary>
    /// <param name="amount">The amount of money.</param>
    /// <param name="currency">The currency of the amount.</param>
    public MonetaryAmount(decimal amount, Currency currency) : this()
    {
        Amount = ValidateAmount(amount);
        Currency = ValidateCurrency(currency);
    }

    private MonetaryAmount() { } // ORM constructor

    public decimal Amount { get; private init; }

    public Currency Currency { get; private init; }

    public static bool operator <(MonetaryAmount left, MonetaryAmount right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(MonetaryAmount left, MonetaryAmount right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(MonetaryAmount left, MonetaryAmount right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(MonetaryAmount left, MonetaryAmount right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left.CompareTo(right) >= 0;
    }

    public static MonetaryAmount operator +(MonetaryAmount left, MonetaryAmount right)
    {
        ArgumentNullException.ThrowIfNull(left);
        return left.Add(right);
    }

    public static MonetaryAmount operator -(MonetaryAmount left, MonetaryAmount right)
    {
        ArgumentNullException.ThrowIfNull(left);
        return left.Subtract(right);
    }

    public int CompareTo(MonetaryAmount? other)
    {
        if (other == null) return 1;

        ThrowOnCurrencyMismatch(other);

        return Amount.CompareTo(other.Amount);
    }

    public MonetaryAmount Add(MonetaryAmount other)
    {
        ArgumentNullException.ThrowIfNull(other);
        ThrowOnCurrencyMismatch(other);

        return new MonetaryAmount(Amount + other.Amount, Currency);
    }

    public MonetaryAmount Subtract(MonetaryAmount other)
    {
        ArgumentNullException.ThrowIfNull(other);
        ThrowOnCurrencyMismatch(other);

        return new MonetaryAmount(Amount - other.Amount, Currency);
    }

    public override string ToString() => $"{Amount} {Currency}";

    private static decimal ValidateAmount(decimal amount)
    {
        amount = decimal.Round(amount, Scale, MidpointRounding.ToEven);

        DomainAssert.Range(
            amount,
            -MaxAmount,
            MaxAmount,
            MonetaryAmountErrorCodes.InvalidAmount,
            $"Amount must fit within precision {Precision} and scale {Scale}; was: {amount}.");

        return amount;
    }

    private static decimal CalculateMaxAmount(int precision, int scale)
    {
        decimal integerLimit = 1m;
        for (var i = 0; i < precision - scale; i++)
            integerLimit *= 10m;

        decimal step = 1m;
        for (var i = 0; i < scale; i++)
            step /= 10m;

        return integerLimit - step; // e.g., 10^11 - 0.01 = 99_999_999_999.99m
    }

    private static Currency ValidateCurrency(Currency currency)
    {
        DomainAssert.Range(currency, MonetaryAmountErrorCodes.InvalidCurrency);
        return currency;
    }

    private void ThrowOnCurrencyMismatch(MonetaryAmount other)
    {
        DomainAssert.True(
            other.Currency == Currency,
            MonetaryAmountErrorCodes.CurrencyConflict,
            "Cannot perform operations on monetary amounts with different currencies."
        );
    }
}
