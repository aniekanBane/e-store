using EStore.ApiService.Domain.Shared;

namespace EStore.ApiService.Domain.Catalog.Categories;

/// <summary>
/// Represents a responsive banner image associated with a <see cref="Category"/>.
/// </summary>
public sealed record CategoryBannerImage
{
    public const int LocationMaxLength = 256;
    public const int AltTextMaxLength = 128;

    public CategoryBannerImage(string location, string? mobileLocation, string? altText)
    {
        Location = ValidateLocation(location);
        MobileLocation = ValidateMobileLocation(mobileLocation);
        AltText = ValidateAltText(altText);
    }

    private CategoryBannerImage() { } // ORM constructor

    public string Location { get; private init; } = null!;

    public string? MobileLocation { get; private init; }

    public string? AltText { get; private init; }

    private static string ValidateLocation(string location)
    {
        DomainAssert.NotBlank(location, CategoryErrorCodes.InvalidBannerImageLocation);

        location = location.Trim();
        DomainAssert.MaxLength(
            location,
            LocationMaxLength,
            CategoryErrorCodes.InvalidBannerImageLocation
        );

        return location;
    }

    private static string? ValidateMobileLocation(string? mobileLocation)
    {
        if (string.IsNullOrWhiteSpace(mobileLocation)) return null;

        mobileLocation = mobileLocation.Trim();
        DomainAssert.MaxLength(
            mobileLocation,
            LocationMaxLength,
            CategoryErrorCodes.InvalidBannerImageLocation
        );

        return mobileLocation;
    }

    private static string? ValidateAltText(string? altText)
    {
        if (string.IsNullOrWhiteSpace(altText)) return null;

        altText = altText.Trim();
        DomainAssert.MaxLength(
            altText,
            AltTextMaxLength,
            CategoryErrorCodes.InvalidBannerImageAltText
        );

        return altText;
    }
}
