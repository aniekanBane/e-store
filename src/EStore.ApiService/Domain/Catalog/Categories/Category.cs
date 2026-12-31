using System.Diagnostics.CodeAnalysis;

using EStore.ApiService.Domain.Shared;
using EStore.ApiService.Domain.Catalog.Products;

namespace EStore.ApiService.Domain.Catalog.Categories;

/// <summary>
/// Represents a category of a <see cref="Product"/> or service.
/// </summary>
public sealed class Category : CatalogRootEntity<CategoryId>
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 1024;
    private const string EntityName = nameof(Category);

    public Category(
        string name,
        string? description,
        bool visible,
        bool enabled,
        SeoMetadata seoMetadata,
        CategoryBannerImage? bannerImage,
        CategoryId? parentCategoryId) : base(enabled, seoMetadata)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        Visible = visible;
        BannerImage = bannerImage;
        ParentCategoryId = parentCategoryId;

        ValidateVisibilityState();

        Id = CategoryId.New();
    }

    private Category() { } // ORM constructor

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool Visible { get; private set; }

    public CategoryBannerImage? BannerImage { get; private set; }

    public CategoryId? ParentCategoryId { get; private set; }

    /// <summary>
    /// Indicates whether this category is a root category (i.e., it has no parent category).
    /// </summary>
    [MemberNotNullWhen(false, nameof(ParentCategoryId))]
    public bool IsRootCategory => !ParentCategoryId.HasValue;

    public void Rename(string name)
    {
        name = ValidateName(name);
        if (Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return;

        Name = name;
    }

    public void SetDescription(string? description)
    {
        description = ValidateDescription(description);
        if (string.Equals(Description, description)) return;

        Description = description;
    }

    public void Show()
    {
        ThrowIfDisabled(EntityName);
        if (Visible) return;

        Visible = true;
    }

    public void Hide()
    {
        if (!Visible) return;

        Visible = false;
    }

    public void SetBannerImage(CategoryBannerImage? bannerImage)
    {
        if (bannerImage == BannerImage) return;

        BannerImage = bannerImage;
    }

    public void SetParentCategory(CategoryId? parentCategoryId)
    {
        DomainAssert.True(
            parentCategoryId != Id,
            CategoryErrorCodes.InvalidParentCategory,
            "A category cannot be its own parent."
        );

        if (parentCategoryId == ParentCategoryId) return;

        ParentCategoryId = parentCategoryId;
    }

    protected override void OnDisabled() => Hide();

    private static string ValidateName(string name)
    {
        DomainAssert.NotBlank(name, CategoryErrorCodes.InvalidName);

        name = name.Trim();
        DomainAssert.MaxLength(
            name,
            NameMaxLength,
            CategoryErrorCodes.InvalidName
        );

        return name;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description)) return null;

        description = description.Trim();
        DomainAssert.MaxLength(
            description,
            DescriptionMaxLength,
            errorCode: CategoryErrorCodes.InvalidDescription
        );

        return description;
    }

    private void ValidateVisibilityState()
    {
        DomainAssert.True(
            !Visible || Enabled,
            CategoryErrorCodes.InvalidVisibilityState,
            "A category cannot be visible if it is disabled."
        );
    }
}
