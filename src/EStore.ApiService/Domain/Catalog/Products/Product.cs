using System.Diagnostics.CodeAnalysis;

using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Shared;

using NodaTime;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents a product in the catalog.
/// </summary>
public sealed class Product : CatalogRootEntity<ProductId>
{
    public const int NameMaxLength = 128;
    public const int DescriptionMaxLength = 512;
    public const int FeaturedImageLocationMaxLength = 256;
    public const int ImagesMaxCount = 10;
    public const int CategoriesMaxCount = 7;

    private const string EntityName = nameof(Product);

    public Product(ProductEntryParameters entryParameters) :
        base(entryParameters.Enabled, entryParameters.SeoMetadata)
    {
        Name = ValidateName(entryParameters.Name);
        Description = ValidateDescription(entryParameters.Description);
        Sku = ValidateSku(entryParameters.Sku);
        StockQuantity = ValidateStockQuantity(entryParameters.StockQuantity);
        Pricing = ValidatePricing(entryParameters.Pricing);
        Visibility = ValidateVisibility(entryParameters.Visibility);
        Featured = entryParameters.Featured;
        RelatedProductsEnabled = entryParameters.RelatedProductsEnabled;

        ValidateVisibilityState();

        Id = ProductId.New();
    }

    private Product() { } // ORM constructor

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public string? FeaturedImageLocation { get; private set; }

    public ProductSku Sku { get; private set; } = null!;

    public int? StockQuantity { get; private set; }

    [MemberNotNullWhen(false, nameof(StockQuantity))]
    public bool UnlimitedStock => !StockQuantity.HasValue;

    public ProductPricing Pricing { get; private set; } = null!;

    public ProductVisibility Visibility { get; private set; } = null!;

    public bool Featured { get; private set; }

    public bool RelatedProductsEnabled { get; private set; }

    private readonly List<ProductImage> _images = [];
    public IReadOnlyCollection<ProductImage> Images => _images.AsReadOnly();

    private readonly List<ProductCategory> _categories = [];
    public IReadOnlyCollection<ProductCategory> Categories => _categories.AsReadOnly();

    private readonly List<RelatedProduct> _relatedProducts = [];
    public IReadOnlyCollection<RelatedProduct> RelatedProducts => _relatedProducts.AsReadOnly();

    public void Rename(string name)
    {
        name = ValidateName(name);
        if (Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return;

        Name = name;
    }

    public void SetDescription(string? description)
    {
        description = ValidateDescription(description);
        if (string.Equals(Description, description)) return;

        Description = description;
    }

    public void SetSku(ProductSku sku)
    {
        sku = ValidateSku(sku);
        if (Sku.Equals(sku)) return;

        Sku = sku;
    }

    public void SetStockQuantity(int? stockQuantity)
    {
        stockQuantity = ValidateStockQuantity(stockQuantity);
        if (StockQuantity.Equals(stockQuantity)) return;

        StockQuantity = stockQuantity;
    }

    public void SetPricing(ProductPricing pricing)
    {
        pricing = ValidatePricing(pricing);
        if (Pricing.Equals(pricing)) return;

        Pricing = pricing;
    }

    public void Publish()
    {
        ThrowIfDisabled(EntityName);
        Visibility = new(ProductVisibilityStatus.Published, null);
    }

    public void Hide()
    {
        Visibility = new(ProductVisibilityStatus.Hidden, null);
    }

    public void SchedulePublish(Instant publishAt)
    {
        ThrowIfDisabled(EntityName);
        Visibility = new(ProductVisibilityStatus.Scheduled, publishAt);
    }

    protected override void OnDisabled() => Hide();

    public void SetFeatured(bool featured)
    {
        if (Featured == featured) return;

        Featured = featured;
    }

    public void SetRelatedProductsEnabled(bool enabled)
    {
        if (RelatedProductsEnabled == enabled) return;

        RelatedProductsEnabled = enabled;
    }

    public void SetFeaturedImageLocation(string imageLocation)
    {
        DomainAssert.NotBlank(imageLocation, ProductErrorCodes.InvalidImageLocation);

        DomainAssert.MaxLength(
            imageLocation,
            FeaturedImageLocationMaxLength,
            ProductErrorCodes.InvalidImageLocation
        );

        DomainAssert.True(
            _images.Any(i => i.Location == imageLocation),
            ProductErrorCodes.ImageNotFound,
            "The specified image location does not exist in the product's images."
        );

        FeaturedImageLocation = imageLocation;
    }

    public void AddImage(ProductImage image)
    {
        DomainAssert.NotNull(image, ProductErrorCodes.InvalidImage);
        if (_images.Any(i => i.Location == image.Location)) return;

        DomainAssert.True(
            (_images.Count + 1) <= ImagesMaxCount,
            ProductErrorCodes.TooManyImages,
            $"A product cannot have more than {ImagesMaxCount} images."
        );

        _images.Add(image);
        FeaturedImageLocation ??= image.Location;
    }

    public void ReorderImages(IReadOnlyList<string> imageLocations)
    {
        DomainAssert.NotNull(imageLocations, ProductErrorCodes.ImagesConflict);
        DomainAssert.True(
            imageLocations.Count == _images.Count,
            ProductErrorCodes.ImagesConflict,
            "The number of image locations must match the number of images."
        );

        var orderMap = new Dictionary<string, int>(
            imageLocations.Count,
            StringComparer.OrdinalIgnoreCase
        );
        for (var i = 0; i < imageLocations.Count; i++)
        {
            var location = imageLocations[i];
            DomainAssert.True(
                location is not null && orderMap.TryAdd(location, i),
                ProductErrorCodes.ImagesConflict,
                $"The image location '{location}' does not exist in the product's images."
            );
        }

        DomainAssert.True(
            _images.All(i => orderMap.ContainsKey(i.Location)),
            ProductErrorCodes.ImagesConflict,
            "Image locations must match the product's existing images."
        );

        _images.Sort((a, b) => orderMap[a.Location].CompareTo(orderMap[b.Location]));
    }

    public void RemoveImage(string imageLocation)
    {
        var image = _images.FirstOrDefault(i => i.Location.Equals(imageLocation));
        if (image is null || !_images.Remove(image)) return;

        if (FeaturedImageLocation == image.Location)
            FeaturedImageLocation = _images.FirstOrDefault()?.Location;
    }

    public void AddToCategory(CategoryId categoryId)
    {
        if (_categories.Any(c => c.CategoryId == categoryId)) return;

        DomainAssert.True(
            (_categories.Count + 1) <= CategoriesMaxCount,
            ProductErrorCodes.TooManyCategories,
            $"A product cannot be assigned to more than {CategoriesMaxCount} categories."
        );

        _categories.Add(new ProductCategory(Id, categoryId));
    }

    public void RemoveFromCategory(CategoryId categoryId)
    {
        var category = _categories.FirstOrDefault(c => c.CategoryId == categoryId);
        if (category is not null)
            _categories.Remove(category);
    }

    public void AddRelatedProduct(ProductId productId, ProductRelationshipType relationshipType)
    {
        if (_relatedProducts.Any(rp => rp.TargetProductId == productId)) return;

        _relatedProducts.Add(new RelatedProduct(Id, productId, relationshipType));
    }

    public void RemoveRelatedProduct(ProductId productId)
    {
        var relatedProduct =
            _relatedProducts.FirstOrDefault(rp => rp.TargetProductId == productId);
        if (relatedProduct is not null)
            _relatedProducts.Remove(relatedProduct);
    }

    #region Validation Helpers

    private static string ValidateName(string name)
    {
        DomainAssert.NotBlank(name, ProductErrorCodes.InvalidName);

        name = name.Trim();
        DomainAssert.MaxLength(name, NameMaxLength, ProductErrorCodes.InvalidName);

        return name;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description)) return null;

        description = description.Trim();
        DomainAssert.MaxLength(
            description,
            DescriptionMaxLength,
            ProductErrorCodes.InvalidDescription
        );

        return description;
    }

    private static ProductSku ValidateSku(ProductSku sku)
    {
        DomainAssert.NotNull(sku, ProductErrorCodes.InvalidSku);
        return sku;
    }

    private static int? ValidateStockQuantity(int? stockQuantity)
    {
        if (stockQuantity.HasValue)
            DomainAssert.NonNegative(stockQuantity.Value, ProductErrorCodes.InvalidStockQuantity);

        return stockQuantity;
    }

    private static ProductPricing ValidatePricing(ProductPricing pricing)
    {
        DomainAssert.NotNull(pricing, ProductErrorCodes.InvalidPricing);
        return pricing;
    }

    private static ProductVisibility ValidateVisibility(ProductVisibility visibility)
    {
        DomainAssert.NotNull(visibility, ProductErrorCodes.InvalidVisibility);
        return visibility;
    }

    private void ValidateVisibilityState()
    {
        DomainAssert.True(
            Visibility.Status == ProductVisibilityStatus.Hidden || Enabled,
            ProductErrorCodes.InvalidVisibilityState,
            "A product cannot be published or scheduled when it is disabled."
        );
    }

    #endregion
}
