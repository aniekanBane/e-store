using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Shared.Exceptions;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

namespace EStore.UnitTests.Domain.Catalog;

public sealed class CategoryTests
{
    [Fact]
    public void Constructor_SetsPropertiesAndGeneratesId()
    {
        // Arrange
        var seoMetadata = SeoMetadataBuilder.Create().UseSeed(1).Build();
        var bannerImage = CategoryBannerImageBuilder.Create().UseSeed(1).Build();
        var parentId = CategoryId.New();

        // Act
        var category = new Category(
            name: "Electronics",
            description: "Devices and accessories",
            visible: true,
            enabled: true,
            seoMetadata: seoMetadata,
            bannerImage: bannerImage,
            parentCategoryId: parentId);

        // Assert
        Assert.NotEqual(Guid.Empty, category.Id.Value);
        Assert.Equal("Electronics", category.Name);
        Assert.Equal("Devices and accessories", category.Description);
        Assert.True(category.Visible);
        Assert.True(category.Enabled);
        Assert.Equal(seoMetadata, category.SeoMetadata);
        Assert.Equal(bannerImage, category.BannerImage);
        Assert.Equal(parentId, category.ParentCategoryId);
        Assert.False(category.IsRootCategory);
    }

    [Fact]
    public void Constructor_TrimsNameAndDescription()
    {
        // Act
        var category = CategoryBuilder.Create()
            .WithName("  Books  ")
            .WithDescription("  All kinds of books  ")
            .Build();

        // Assert
        Assert.Equal("Books", category.Name);
        Assert.Equal("All kinds of books", category.Description);
    }

    [Theory]
    [InlineData(null, Label = "Null description")]
    [InlineData("", Label = "Empty description")]
    [InlineData("   ", Label = "Whitespace description")]
    public void Constructor_NormalizesBlankDescriptionToNull(string? description)
    {
        // Act
        var category = CategoryBuilder.Create()
            .WithDescription(description)
            .Build();

        // Assert
        Assert.Null(category.Description);
    }

    [Theory]
    [InlineData(null, Label = "Null name")]
    [InlineData("", Label = "Empty name")]
    [InlineData("   ", Label = "Whitespace name")]
    public void Constructor_ThrowsWhenNameIsBlank(string? name)
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBuilder.Create().WithName(name!).Build());

        Assert.Equal(CategoryErrorCodes.InvalidName, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_AcceptsNameAtMaxLength()
    {
        // Arrange
        var name = new string('a', Category.NameMaxLength);

        // Act
        var category = CategoryBuilder.Create().WithName(name).Build();

        // Assert
        Assert.Equal(name, category.Name);
    }

    [Fact]
    public void Constructor_ThrowsWhenNameExceedsMaxLength()
    {
        // Arrange
        var name = new string('a', Category.NameMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBuilder.Create().WithName(name).Build());

        Assert.Equal(CategoryErrorCodes.InvalidName, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_AcceptsDescriptionAtMaxLength()
    {
        // Arrange
        var description = new string('d', Category.DescriptionMaxLength);

        // Act
        var category = CategoryBuilder.Create().WithDescription(description).Build();

        // Assert
        Assert.Equal(description, category.Description);
    }

    [Fact]
    public void Constructor_ThrowsWhenDescriptionExceedsMaxLength()
    {
        // Arrange
        var description = new string('d', Category.DescriptionMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBuilder.Create().WithDescription(description).Build());

        Assert.Equal(CategoryErrorCodes.InvalidDescription, exception.ErrorCode);
    }

    [Fact]
    public void Constructor_ThrowsWhenVisibleAndDisabled()
    {
        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            CategoryBuilder.Create()
                .WithVisibility(true)
                .WithEnabled(false)
                .Build());

        Assert.Equal(CategoryErrorCodes.InvalidVisibilityState, exception.ErrorCode);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void Constructor_AllowsValidVisibilityAndEnabledCombinations(bool visible, bool enabled)
    {
        // Act
        var category = CategoryBuilder.Create()
            .WithVisibility(visible)
            .WithEnabled(enabled)
            .Build();

        // Assert
        Assert.Equal(visible, category.Visible);
        Assert.Equal(enabled, category.Enabled);
    }

    [Fact]
    public void IsRootCategory_ReturnsTrueWhenParentIsNull()
    {
        // Act
        var category = CategoryBuilder.Create()
            .WithParentCategoryId(null)
            .Build();

        // Assert
        Assert.True(category.IsRootCategory);
    }

    [Fact]
    public void Rename_UpdatesTrimmedName()
    {
        // Arrange
        var category = CategoryBuilder.Create().WithName("Books").Build();

        // Act
        category.Rename("  Novels  ");

        // Assert
        Assert.Equal("Novels", category.Name);
    }

    [Fact]
    public void Rename_IgnoresCaseOnlyChange()
    {
        // Arrange
        var category = CategoryBuilder.Create().WithName("Books").Build();

        // Act
        category.Rename("books");

        // Assert
        Assert.Equal("Books", category.Name);
    }

    [Theory]
    [InlineData(null, Label = "Null name")]
    [InlineData("", Label = "Empty name")]
    [InlineData("   ", Label = "Whitespace name")]
    public void Rename_ThrowsWhenNameIsBlank(string? name)
    {
        // Arrange
        var category = CategoryBuilder.Create().Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => category.Rename(name!));

        Assert.Equal(CategoryErrorCodes.InvalidName, exception.ErrorCode);
    }

    [Fact]
    public void Rename_ThrowsWhenNameExceedsMaxLength()
    {
        // Arrange
        var category = CategoryBuilder.Create().Build();
        var name = new string('a', Category.NameMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => category.Rename(name));

        Assert.Equal(CategoryErrorCodes.InvalidName, exception.ErrorCode);
    }

    [Fact]
    public void SetDescription_UpdatesAndTrimsDescription()
    {
        // Arrange
        var category = CategoryBuilder.Create().Build();

        // Act
        category.SetDescription("  Updated description  ");

        // Assert
        Assert.Equal("Updated description", category.Description);
    }

    [Theory]
    [InlineData(null, Label = "Null description")]
    [InlineData("", Label = "Empty description")]
    [InlineData("   ", Label = "Whitespace description")]
    public void SetDescription_ClearsDescriptionWhenBlank(string? description)
    {
        // Arrange
        var category = CategoryBuilder.Create()
            .WithDescription("Existing description")
            .Build();

        // Act
        category.SetDescription(description);

        // Assert
        Assert.Null(category.Description);
    }

    [Fact]
    public void SetDescription_ThrowsWhenDescriptionExceedsMaxLength()
    {
        // Arrange
        var category = CategoryBuilder.Create().Build();
        var description = new string('d', Category.DescriptionMaxLength + 1);

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() => category.SetDescription(description));

        Assert.Equal(CategoryErrorCodes.InvalidDescription, exception.ErrorCode);
    }

    [Fact]
    public void Show_SetsVisibleTrueWhenEnabled()
    {
        // Arrange
        var category = CategoryBuilder.Create()
            .WithVisibility(false)
            .WithEnabled(true)
            .Build();

        // Act
        category.Show();

        // Assert
        Assert.True(category.Visible);
    }

    [Fact]
    public void Show_ThrowsWhenDisabled()
    {
        // Arrange
        var category = CategoryBuilder.Create()
            .WithVisibility(false)
            .WithEnabled(false)
            .Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(category.Show);

        Assert.Equal("Category.Disabled", exception.ErrorCode);
    }

    [Fact]
    public void Hide_SetsVisibleFalse()
    {
        // Arrange
        var category = CategoryBuilder.Create()
            .WithVisibility(true)
            .WithEnabled(true)
            .Build();

        // Act
        category.Hide();

        // Assert
        Assert.False(category.Visible);
    }

    [Fact]
    public void Disable_DisablesAndHidesCategory()
    {
        // Arrange
        var category = CategoryBuilder.Create()
            .WithVisibility(true)
            .WithEnabled(true)
            .Build();

        // Act
        category.Disable();

        // Assert
        Assert.False(category.Enabled);
        Assert.False(category.Visible);
    }

    [Fact]
    public void Enable_EnablesCategoryWithoutShowingIt()
    {
        // Arrange
        var category = CategoryBuilder.Create()
            .WithVisibility(false)
            .WithEnabled(false)
            .Build();

        // Act
        category.Enable();

        // Assert
        Assert.True(category.Enabled);
        Assert.False(category.Visible);
    }

    [Fact]
    public void SetBannerImage_UpdatesAndClearsBannerImage()
    {
        // Arrange
        var category = CategoryBuilder.Create().WithBannerImage(null).Build();
        var bannerImage = CategoryBannerImageBuilder.Create().UseSeed(1).Build();

        // Act & Assert
        category.SetBannerImage(bannerImage);
        Assert.Equal(bannerImage, category.BannerImage);

        category.SetBannerImage(null);
        Assert.Null(category.BannerImage);
    }

    [Fact]
    public void SetParentCategory_UpdatesAndClearsParentCategory()
    {
        // Arrange
        var category = CategoryBuilder.Create().WithParentCategoryId(null).Build();
        var parentId = CategoryId.New();

        // Act
        category.SetParentCategory(parentId);

        // Assert
        Assert.Equal(parentId, category.ParentCategoryId);
        Assert.False(category.IsRootCategory);

        // Act
        category.SetParentCategory(null);

        // Assert
        Assert.Null(category.ParentCategoryId);
        Assert.True(category.IsRootCategory);
    }

    [Fact]
    public void SetParentCategory_ThrowsWhenSettingSelfAsParent()
    {
        // Arrange
        var category = CategoryBuilder.Create().Build();

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            category.SetParentCategory(category.Id));

        Assert.Equal(CategoryErrorCodes.InvalidParentCategory, exception.ErrorCode);
    }
}
