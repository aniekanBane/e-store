using EStore.ApiService.Domain.Catalog;

namespace EStore.TestHelpers.DataGenerators.Builders.Catalog;

public sealed class SeoMetadataBuilder :
    BaseBuilder<SeoMetadataBuilder, SeoMetadata>, ISeedableBuilder<SeoMetadataBuilder>
{
    private string _slug = "test-slug";
    private string? _title = null;
    private string? _description = null;
    private string? _socialImageLocation = null;

    public SeoMetadataBuilder UseSeed(int seed)
    {
        _slug = $"test-slug-{seed}";
        _title = $"Test SEO Title {seed}";
        _description = $"Test SEO Description {seed}";
        _socialImageLocation = $"/test-images/seo/{seed}.png";

        return this;
    }

    public SeoMetadataBuilder WithSlug(string slug)
    {
        _slug = slug;
        return this;
    }

    public SeoMetadataBuilder WithTitle(string? title)
    {
        _title = title;
        return this;
    }

    public SeoMetadataBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public SeoMetadataBuilder WithSocialImageLocation(string? socialImageLocation)
    {
        _socialImageLocation = socialImageLocation;
        return this;
    }

    public override SeoMetadata Build()
    {
        return new SeoMetadata(
            slug: _slug,
            title: _title,
            description: _description,
            socialImageLocation: _socialImageLocation
        );
    }
}
