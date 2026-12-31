using System.Text.RegularExpressions;

using EStore.ApiService.Domain.Shared;

namespace EStore.ApiService.Domain.Catalog;

/// <summary>
/// Represents SEO metadata for a catalog entity.
/// </summary>
public sealed partial record SeoMetadata
{
    public const int SlugMaxLength = 100;
    public const int TitleMaxLength = 60;
    public const int DescriptionMaxLength = 160;
    public const int SocialImageLocationMaxLength = 256;
    public const string SlugRegexPattern = @"^[a-z0-9]+(?:[-/][a-z0-9]+)*$";

    public SeoMetadata(string slug) : this(slug, null, null, null) { }

    public SeoMetadata(
        string slug,
        string? title,
        string? description,
        string? socialImageLocation) : this()
    {
        Slug = ValidateSlug(slug);
        Title = ValidateTitle(title);
        Description = ValidateDescription(description);
        SocialImageLocation = ValidateSocialImageLocation(socialImageLocation);
    }

    private SeoMetadata() { } // ORM constructor

    public string Slug { get; private init; } = null!;

    public string? Title { get; private init; }

    public string? Description { get; private init; }

    public string? SocialImageLocation { get; private init; }

    private static string ValidateSlug(string slug)
    {
        DomainAssert.NotBlank(slug, SeoMetadataErrorCodes.InvalidSlug);

        slug = slug.Trim().ToLowerInvariant();
        DomainAssert.MaxLength(slug, SlugMaxLength, SeoMetadataErrorCodes.InvalidSlug);

        DomainAssert.True(
            SlugRegex().IsMatch(slug),
            SeoMetadataErrorCodes.InvalidSlug,
            $"Invalid slug format: '{slug}'."
        );

        return slug;
    }

    private static string? ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;

        title = title.Trim();
        DomainAssert.MaxLength(title, TitleMaxLength, SeoMetadataErrorCodes.InvalidTitle);

        return title;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description)) return null;

        description = description.Trim();
        DomainAssert.MaxLength(
            description,
            DescriptionMaxLength,
            SeoMetadataErrorCodes.InvalidDescription
        );

        return description;
    }

    private static string? ValidateSocialImageLocation(string? socialImageLocation)
    {
        if (string.IsNullOrWhiteSpace(socialImageLocation)) return null;

        socialImageLocation = socialImageLocation.Trim();
        DomainAssert.MaxLength(
            socialImageLocation,
            SocialImageLocationMaxLength,
            SeoMetadataErrorCodes.InvalidSocialImageLocation
        );

        return socialImageLocation;
    }

    [GeneratedRegex(SlugRegexPattern)]
    private static partial Regex SlugRegex();
}
