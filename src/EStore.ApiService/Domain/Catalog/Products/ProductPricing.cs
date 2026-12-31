using System.Diagnostics.CodeAnalysis;

using EStore.ApiService.Domain.Shared;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.ApiService.Domain.Shared.ValueObjects;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents the pricing information for a <see cref="Product"/>.
/// </summary>
public sealed record ProductPricing
{
    public ProductPricing(Currency currency, decimal unitPrice, decimal? salePrice) :
        this(new(unitPrice, currency), salePrice.HasValue ? new(salePrice.Value, currency) : null)
    { }

    public ProductPricing(MonetaryAmount unitPrice, MonetaryAmount? salePrice) : this()
    {
        DomainAssert.NotNull(unitPrice, ProductErrorCodes.InvalidUnitPrice);
        DomainAssert.NonNegative(unitPrice.Amount, ProductErrorCodes.InvalidUnitPrice);

        if (salePrice is not null)
        {
            DomainAssert.True(
                salePrice.Currency == unitPrice.Currency,
                ProductErrorCodes.PricingCurrencyConflict,
                "Unit price and sale price must use the same currency."
            );

            DomainAssert.Positive(salePrice.Amount, ProductErrorCodes.InvalidSalePrice);

            DomainAssert.True(
                salePrice < unitPrice,
                ProductErrorCodes.InvalidSalePrice,
                "Sale price must be lower than the unit price."
            );
        }

        UnitPrice = unitPrice;
        SalePrice = salePrice;
    }

    private ProductPricing() { } // ORM constructor

    public MonetaryAmount UnitPrice { get; private init; } = null!;

    public MonetaryAmount? SalePrice { get; private init; }

    [MemberNotNullWhen(true, nameof(SalePrice))]
    public bool OnSale => SalePrice != null;
}
