using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.TestHelpers.Utilities;

namespace EStore.TestHelpers.DataGenerators.Builders.Catalog;

public sealed class ProductBuilder :
    BaseBuilder<ProductBuilder, Product>, ISeedableBuilder<ProductBuilder>
{
    private ProductId? _id = null;
    private string _name = "Test Product";
    private string? _description = null;
    private ProductSku _sku = new("SKU-TEST-001");
    private int? _stockQuantity = 10;
    private ProductPricing _pricing = new(Currency.USD, 10m, null);
    private ProductVisibility _visibility = new(ProductVisibilityStatus.Hidden, null);
    private bool _enabled = true;
    private SeoMetadata _seoMetadata =
        SeoMetadataBuilder.Create().WithSlug("test-product").Build();
    private bool _featured = false;
    private bool _relatedProductsEnabled = false;
    private string? _featuredImageLocation = null;
    private readonly List<ProductImage> _images = [];
    private readonly List<CategoryId> _categoryIds = [];
    private readonly List<(ProductId ProductId, ProductRelationshipType RelationshipType)> _relatedProducts = [];

    public ProductBuilder UseSeed(int seed)
    {
        _name = $"Test Product {seed}";
        _description = $"Description for Test Product {seed}";
        _sku = new($"SKU-TEST-{seed:D3}");
        _seoMetadata = SeoMetadataBuilder.Create().WithSlug($"test-product-{seed}").Build();

        return this;
    }

    public ProductBuilder WithId(ProductId id)
    {
        _id = id;
        return this;
    }

    public ProductBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public ProductBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public ProductBuilder WithSku(ProductSku sku)
    {
        _sku = sku;
        return this;
    }

    public ProductBuilder WithStockQuantity(int? stockQuantity)
    {
        _stockQuantity = stockQuantity;
        return this;
    }

    public ProductBuilder WithPricing(ProductPricing pricing)
    {
        _pricing = pricing;
        return this;
    }

    public ProductBuilder WithVisibility(ProductVisibility visibility)
    {
        _visibility = visibility;
        return this;
    }

    public ProductBuilder WithEnabled(bool enabled)
    {
        _enabled = enabled;
        return this;
    }

    public ProductBuilder WithSeoMetadata(SeoMetadata seoMetadata)
    {
        _seoMetadata = seoMetadata;
        return this;
    }

    public ProductBuilder WithFeatured(bool featured)
    {
        _featured = featured;
        return this;
    }

    public ProductBuilder WithRelatedProductsEnabled(bool relatedProductsEnabled)
    {
        _relatedProductsEnabled = relatedProductsEnabled;
        return this;
    }

    public ProductBuilder WithImage(ProductImage image, bool featured = false)
    {
        if (!_images.Any(img => img.Location == image.Location))
            _images.Add(image);

        if (featured)
            _featuredImageLocation = image.Location;

        return this;
    }

    public ProductBuilder WithImages(params IEnumerable<ProductImage> images)
    {
        foreach (var image in images)
            WithImage(image);

        return this;
    }

    public ProductBuilder WithCategoryId(CategoryId categoryId)
    {
        if (!_categoryIds.Contains(categoryId))
            _categoryIds.Add(categoryId);

        return this;
    }

    public ProductBuilder WithCategoryIds(params IEnumerable<CategoryId> categoryIds)
    {
        foreach (var categoryId in categoryIds)
            WithCategoryId(categoryId);

        return this;
    }

    public ProductBuilder WithRelatedProduct(
        ProductId relatedProductId, ProductRelationshipType relationshipType)
    {
        if (!_relatedProducts.Any(rp => rp.ProductId == relatedProductId))
            _relatedProducts.Add((relatedProductId, relationshipType));

        return this;
    }

    public override Product Build()
    {
        var parameters = new ProductEntryParameters
        {
            Name = _name,
            Description = _description,
            Sku = _sku,
            StockQuantity = _stockQuantity,
            Pricing = _pricing,
            Visibility = _visibility,
            Enabled = _enabled,
            SeoMetadata = _seoMetadata,
            Featured = _featured,
            RelatedProductsEnabled = _relatedProductsEnabled
        };
        var product = new Product(parameters);

        if (_id.HasValue)
            product.SetId(_id.Value);

        foreach (var image in _images)
            product.AddImage(image);

        if (_featuredImageLocation != null)
            product.SetFeaturedImageLocation(_featuredImageLocation);

        if (_categoryIds.Count > 0)
        {
            var categoryAssociations = _categoryIds.Select(
                categoryId => new ProductCategory(product.Id, categoryId)
            ).ToList();

            product.SetField("_categories", categoryAssociations);
        }

        if (_relatedProducts.Count > 0)
        {
            var relatedProducts = _relatedProducts.Select(
                rp => new RelatedProduct(product.Id, rp.ProductId, rp.RelationshipType)
            ).ToList();

            product.SetField("_relatedProducts", relatedProducts);
        }

        return product;
    }
}
