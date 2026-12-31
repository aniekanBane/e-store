using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Categories;
using EStore.TestHelpers.Utilities;

namespace EStore.TestHelpers.DataGenerators.Builders.Catalog;

public sealed class CategoryBuilder :
    BaseBuilder<CategoryBuilder, Category>, ISeedableBuilder<CategoryBuilder>
{
    private CategoryId? _id = null;
    private string _name = "Test Category";
    private string? _description = null;
    private bool _visible = true;
    private bool _enabled = true;
    private SeoMetadata _seoMetadata =
        SeoMetadataBuilder.Create().WithSlug("test-category").Build();
    private CategoryBannerImage? _bannerImage = null;
    private CategoryId? _parentCategoryId = null;

    public CategoryBuilder UseSeed(int seed)
    {
        _name = $"Test Category {seed}";
        _description = $"Description for Test Category {seed}";
        _seoMetadata = SeoMetadataBuilder.Create().WithSlug($"test-category-{seed}").Build();
        _bannerImage = CategoryBannerImageBuilder.Create().UseSeed(seed);

        return this;
    }

    public CategoryBuilder WithId(CategoryId id)
    {
        _id = id;
        return this;
    }

    public CategoryBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public CategoryBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public CategoryBuilder WithVisibility(bool visible)
    {
        _visible = visible;
        return this;
    }

    public CategoryBuilder WithEnabled(bool enabled)
    {
        _enabled = enabled;
        return this;
    }

    public CategoryBuilder WithSeoMetadata(SeoMetadata seoMetadata)
    {
        _seoMetadata = seoMetadata;
        return this;
    }

    public CategoryBuilder WithBannerImage(CategoryBannerImage? bannerImage)
    {
        _bannerImage = bannerImage;
        return this;
    }

    public CategoryBuilder WithParentCategoryId(CategoryId? parentCategoryId)
    {
        _parentCategoryId = parentCategoryId;
        return this;
    }

    public override Category Build()
    {
        var category = new Category(
            name: _name,
            description: _description,
            visible: _visible,
            enabled: _enabled,
            seoMetadata: _seoMetadata,
            bannerImage: _bannerImage,
            parentCategoryId: _parentCategoryId
        );

        if (_id.HasValue)
            category.SetId(_id.Value);

        if (_parentCategoryId.HasValue && _parentCategoryId.Value == category.Id)
            throw new InvalidOperationException("A category cannot be its own parent.");

        return category;
    }
}
