namespace EStore.ApiService.Domain.Catalog.Products;

public record class ProductEntryParameters
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required ProductSku Sku { get; init; }
    public int? StockQuantity { get; init; }
    public required ProductPricing Pricing { get; init; }
    public required ProductVisibility Visibility { get; init; }
    public bool Featured { get; init; }
    public bool RelatedProductsEnabled { get; init; }
    public bool Enabled { get; init; }
    public required SeoMetadata SeoMetadata { get; init; }
}
