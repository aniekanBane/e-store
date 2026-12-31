namespace EStore.ApiService.Domain.Catalog.Products;

internal static class ProductErrorCodes
{
    public const string InvalidName = "Product.InvalidName";
    public const string InvalidDescription = "Product.InvalidDescription";
    public const string InvalidSku = "Product.InvalidSku";
    public const string InvalidStockQuantity = "Product.InvalidStockQuantity";
    public const string InvalidPricing = "Product.InvalidPricing";
    public const string InvalidUnitPrice = "Product.Pricing.InvalidUnitPrice";
    public const string InvalidSalePrice = "Product.Pricing.InvalidSalePrice";
    public const string PricingCurrencyConflict = "Product.Pricing.CurrencyConflict";
    public const string ImageNotFound = "Product.ImageNotFound";
    public const string ImagesConflict = "Product.ImagesConflict";
    public const string InvalidImage = "Product.InvalidImage";
    public const string TooManyImages = "Product.TooManyImages";
    public const string InvalidImageLocation = "Product.Image.InvalidLocation";
    public const string InvalidImageAltText = "Product.Image.InvalidAltText";
    public const string InvalidVisibility = "Product.InvalidVisibility";
    public const string InvalidVisibilityStatus = "Product.Visibility.InvalidStatus";
    public const string InvalidVisibilityPublishDate = "Product.Visibility.InvalidPublishDate";
    public const string InvalidVisibilityState = "Product.InvalidVisibilityState";
    public const string TooManyCategories = "Product.TooManyCategories";
    public const string InvalidRelatedProductRelationshipType =
        "Product.RelatedProduct.InvalidRelationshipType";
    public const string RelatedProductSelfReference = "Product.RelatedProduct.SelfReference";
}
