using EStore.ApiService.Domain.Catalog.Products;

namespace EStore.TestHelpers.DataGenerators.Builders.Catalog;

public sealed class ProductImageBuilder :
    BaseBuilder<ProductImageBuilder, ProductImage>, ISeedableBuilder<ProductImageBuilder>
{
    private string _location = "test-images/products/test-product-image.png";
    private string? _altText = "Test Product Image";

    public ProductImageBuilder UseSeed(int seed)
    {
        _location = $"test-images/products/image-{seed}.png";
        _altText = $"Test Product Image {seed}";

        return this;
    }

    public ProductImageBuilder WithLocation(string location)
    {
        _location = location;
        return this;
    }

    public ProductImageBuilder WithAltText(string? altText)
    {
        _altText = altText;
        return this;
    }

    public override ProductImage Build() => new(location: _location, altText: _altText);
}
