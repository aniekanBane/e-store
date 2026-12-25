namespace EStore.ApiService.Domain.Shared.Enums;

/// <summary>
/// Provides extension methods for <see cref="Currency"/>.
/// </summary>
public static class CurrencyExtensions
{
    public static string GetName(this Currency currency) => currency switch
    {
        Currency.EUR => "Euro",
        Currency.USD => "United States Dollar",
        Currency.GBP => "Great British Pound",
        Currency.NGN => "Nigerian Naira",
        Currency.CHF => "Swiss Franc",
        Currency.JPY => "Japanese Yen",
        _ => throw new ArgumentOutOfRangeException(nameof(currency), currency, null)
    };

    public static string GetSymbol(this Currency currency) => currency switch
    {
        Currency.EUR => "€",
        Currency.USD => "$",
        Currency.GBP => "£",
        Currency.NGN => "₦",
        Currency.CHF => "CHF",
        Currency.JPY => "¥",
        _ => throw new ArgumentOutOfRangeException(nameof(currency), currency, null)
    };
}
