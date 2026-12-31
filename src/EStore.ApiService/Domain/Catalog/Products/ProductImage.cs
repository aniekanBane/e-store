using EStore.ApiService.Domain.Shared;

namespace EStore.ApiService.Domain.Catalog.Products;

/// <summary>
/// Represents an image associated with a <see cref="Product"/>.
/// </summary>
public sealed record ProductImage
{
    public const int LocationMaxLength = 256;
    public const int AltTextMaxLength = 128;

    public ProductImage(string location, string? altText) : this()
    {
        Location = ValidateLocation(location);
        AltText = ValidateAltText(altText);
    }

    private ProductImage() { } // ORM constructor

    public string Location { get; private init; } = null!;

    public string? AltText { get; private init; }

    private static string ValidateLocation(string location)
    {
        DomainAssert.NotBlank(location, ProductErrorCodes.InvalidImageLocation);

        location = location.Trim();
        DomainAssert.MaxLength(
            location,
            LocationMaxLength,
            ProductErrorCodes.InvalidImageLocation
        );

        return location;
    }

    private static string? ValidateAltText(string? altText)
    {
        if (string.IsNullOrWhiteSpace(altText)) return null;

        altText = altText.Trim();
        DomainAssert.MaxLength(
            altText,
            AltTextMaxLength,
            ProductErrorCodes.InvalidImageAltText
        );

        return altText;
    }
}
