using System.Text.RegularExpressions;

using EStore.ApiService.Domain.Shared;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents a SKU (Stock Keeping Unit) for a <see cref="Product"/>.
/// </summary>
public sealed partial record ProductSku
{
    public const int Length = 12;
    public const string Pattern = @"^[A-Z](?:(-|_)?[A-Z0-9]+)+$";

    public ProductSku(string sku)
    {
        Value = ValidateValue(sku);
    }

    private ProductSku() { } // ORM constructor

    public static explicit operator string(ProductSku sku) => sku.Value;

    public string Value { get; private init; } = null!;

    public override string ToString() => Value;

    private static string ValidateValue(string sku)
    {
        DomainAssert.NotBlank(sku, ProductErrorCodes.InvalidSku);

        sku = sku.Trim().ToUpperInvariant();
        DomainAssert.ExactLength(sku, Length, ProductErrorCodes.InvalidSku);
        DomainAssert.True(
            SkuRegex().IsMatch(sku),
            ProductErrorCodes.InvalidSku,
            "SKU must start with an uppercase letter and " +
                "can contain uppercase letters, numbers, hyphens, and underscores."
        );

        return sku;
    }

    [GeneratedRegex(Pattern)]
    private static partial Regex SkuRegex();
}
