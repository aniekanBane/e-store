using EStore.ApiService.Domain.Catalog.Categories;

namespace EStore.TestHelpers.DataGenerators.Builders.Catalog;

public sealed class CategoryBannerImageBuilder :
    BaseBuilder<CategoryBannerImageBuilder, CategoryBannerImage>,
    ISeedableBuilder<CategoryBannerImageBuilder>
{
    private string _location = "/test-images/categories/default-banner.png";
    private string? _mobileLocation = null;
    private string? _altText = "Test banner image";

    public CategoryBannerImageBuilder UseSeed(int seed)
    {
        _location = $"/test-images/categories/banner-{seed}.png";
        _mobileLocation = $"/test-images/categories/banner-{seed}-mobile.png";
        _altText = $"Test Banner image {seed}";

        return this;
    }

    public CategoryBannerImageBuilder WithLocation(string location)
    {
        _location = location;
        return this;
    }

    public CategoryBannerImageBuilder WithMobileLocation(string? mobileLocation)
    {
        _mobileLocation = mobileLocation;
        return this;
    }

    public CategoryBannerImageBuilder WithAltText(string? altText)
    {
        _altText = altText;
        return this;
    }

    public override CategoryBannerImage Build()
    {
        return new CategoryBannerImage(
            location: _location,
            mobileLocation: _mobileLocation,
            altText: _altText
        );
    }
}
