using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class SeoMetadataTests
{
    [Fact]
    public void SlugConstructor_SetsSlugAndLeavesOptionalFieldsNull()
    {
        // Act
        var metadata = new SeoMetadata("electronics/phones");

        // Assert
        Assert.Equal("electronics/phones", metadata.Slug);
        Assert.Null(metadata.Title);
        Assert.Null(metadata.Description);
        Assert.Null(metadata.SocialImageLocation);
    }

    [Fact]
    public void Constructor_SetsAndTrimsAllProperties()
    {
        // Act
        var metadata = new SeoMetadata(
            slug: "  Electronics/Phones  ",
            title: "  Phones  ",
            description: "  Shop all phones  ",
            socialImageLocation: "  /images/phones.png  ");

        // Assert
        Assert.Equal("electronics/phones", metadata.Slug);
        Assert.Equal("Phones", metadata.Title);
        Assert.Equal("Shop all phones", metadata.Description);
        Assert.Equal("/images/phones.png", metadata.SocialImageLocation);
    }

    [Theory]
    [InlineData("books")]
    [InlineData("summer-sale")]
    [InlineData("electronics/phones")]
    [InlineData("item-123/sub-2")]
    public void Constructor_AcceptsValidSlugFormats(string slug)
    {
        // Act
        var metadata = SeoMetadataBuilder.Create().WithSlug(slug).Build();

        // Assert
        Assert.Equal(slug, metadata.Slug);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ThrowsWhenSlugIsBlank(string? slug)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            SeoMetadataBuilder.Create().WithSlug(slug!).Build());

        Assert.Equal(SeoMetadataErrorCodes.InvalidSlug, exception.ErrorCode);
    }

    [Theory]
    [InlineData("-leading")]
    [InlineData("trailing-")]
    [InlineData("/leading")]
    [InlineData("trailing/")]
    [InlineData("double--dash")]
    [InlineData("double//slash")]
    [InlineData("mixed-/separator")]
    [InlineData("has spaces")]
    [InlineData("invalid_underscore")]
    [InlineData("invalid!char")]
    public void Constructor_ThrowsWhenSlugFormatIsInvalid(string slug)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            SeoMetadataBuilder.Create().WithSlug(slug).Build());

        Assert.Equal(SeoMetadataErrorCodes.InvalidSlug, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_AcceptsSlugAtMaxLength()
    {
        // Arrange
        var slug = new string('a', SeoMetadata.SlugMaxLength);

        // Act
        var metadata = SeoMetadataBuilder.Create().WithSlug(slug).Build();

        // Assert
        Assert.Equal(slug, metadata.Slug);
    }

    [Fact]
    public void Constructor_ThrowsWhenSlugExceedsMaxLength()
    {
        // Arrange
        var slug = new string('a', SeoMetadata.SlugMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            SeoMetadataBuilder.Create().WithSlug(slug).Build());

        Assert.Equal(SeoMetadataErrorCodes.InvalidSlug, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NormalizesBlankTitleToNull(string? title)
    {
        // Act
        var metadata = SeoMetadataBuilder.Create().WithTitle(title).Build();

        // Assert
        Assert.Null(metadata.Title);
    }

    [Fact]
    public void Constructor_AcceptsTitleAtMaxLength()
    {
        // Arrange
        var title = new string('t', SeoMetadata.TitleMaxLength);

        // Act
        var metadata = SeoMetadataBuilder.Create().WithTitle(title).Build();

        // Assert
        Assert.Equal(title, metadata.Title);
    }

    [Fact]
    public void Constructor_ThrowsWhenTitleExceedsMaxLength()
    {
        // Arrange
        var title = new string('t', SeoMetadata.TitleMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            SeoMetadataBuilder.Create().WithTitle(title).Build());

        Assert.Equal(SeoMetadataErrorCodes.InvalidTitle, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NormalizesBlankDescriptionToNull(string? description)
    {
        // Act
        var metadata = SeoMetadataBuilder.Create().WithDescription(description).Build();

        // Assert
        Assert.Null(metadata.Description);
    }

    [Fact]
    public void Constructor_AcceptsDescriptionAtMaxLength()
    {
        // Arrange
        var description = new string('d', SeoMetadata.DescriptionMaxLength);

        // Act
        var metadata = SeoMetadataBuilder.Create().WithDescription(description).Build();

        // Assert
        Assert.Equal(description, metadata.Description);
    }

    [Fact]
    public void Constructor_ThrowsWhenDescriptionExceedsMaxLength()
    {
        // Arrange
        var description = new string('d', SeoMetadata.DescriptionMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            SeoMetadataBuilder.Create().WithDescription(description).Build());

        Assert.Equal(SeoMetadataErrorCodes.InvalidDescription, exception.ErrorCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NormalizesBlankSocialImageLocationToNull(string? location)
    {
        // Act
        var metadata = SeoMetadataBuilder.Create().WithSocialImageLocation(location).Build();

        // Assert
        Assert.Null(metadata.SocialImageLocation);
    }

    [Fact]
    public void Constructor_AcceptsSocialImageLocationAtMaxLength()
    {
        // Arrange
        var location = new string('i', SeoMetadata.SocialImageLocationMaxLength);

        // Act
        var metadata = SeoMetadataBuilder.Create().WithSocialImageLocation(location).Build();

        // Assert
        Assert.Equal(location, metadata.SocialImageLocation);
    }

    [Fact]
    public void Constructor_ThrowsWhenSocialImageLocationExceedsMaxLength()
    {
        // Arrange
        var location = new string('i', SeoMetadata.SocialImageLocationMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            SeoMetadataBuilder.Create().WithSocialImageLocation(location).Build());

        Assert.Equal(SeoMetadataErrorCodes.InvalidSocialImageLocation, exception.ErrorCode);
    }

    [Fact]
    public void Equality_TreatsNormalizedValuesAsEqual()
    {
        // Arrange
        var left = new SeoMetadata("  Books  ", "  Title  ", "  Desc  ", "  /img.png  ");
        var right = new SeoMetadata("books", "Title", "Desc", "/img.png");

        // Assert
        Assert.Equal(left, right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }
}
