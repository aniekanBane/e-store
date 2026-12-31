namespace EStore.ApiService.Domain.Catalog.Categories;

[Vogen.ValueObject<Guid>]
public readonly partial struct CategoryId
{
    public static CategoryId New() => From(Guid.CreateVersion7());
}
