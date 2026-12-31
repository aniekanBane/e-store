namespace EStore.ApiService.Domain.Catalog.Categories;

internal static class CategoryErrorCodes
{
    public const string InvalidName = "Category.InvalidName";
    public const string InvalidDescription = "Category.InvalidDescription";
    public const string InvalidVisibilityState = "Category.InvalidVisibilityState";
    public const string InvalidParentCategory = "Category.InvalidParentCategory";
    public const string InvalidBannerImageLocation = "Category.BannerImage.InvalidLocation";
    public const string InvalidBannerImageAltText = "Category.BannerImage.InvalidAltText";
}
