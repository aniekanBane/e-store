namespace EStore.ApiService.Domain.Catalog.Products;

[Vogen.ValueObject<Guid>]
public readonly partial struct ProductId
{
    public static ProductId New() => From(Guid.CreateVersion7());
}
