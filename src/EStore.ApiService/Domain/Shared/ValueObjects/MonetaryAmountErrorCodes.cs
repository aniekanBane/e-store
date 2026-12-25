namespace EStore.ApiService.Domain.Shared.ValueObjects;

public static class MonetaryAmountErrorCodes
{
    public const string CurrencyConflict = "MonetaryAmount.CurrencyConflict";
    public const string InvalidCurrency = "MonetaryAmount.InvalidCurrency";
    public const string InvalidAmount = "MonetaryAmount.InvalidAmount";
}
