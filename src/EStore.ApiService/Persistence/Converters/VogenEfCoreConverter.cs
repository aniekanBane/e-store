using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;

namespace EStore.ApiService.Persistence.Converters;

[Vogen.EfCoreConverter<CategoryId>]
[Vogen.EfCoreConverter<ProductId>]
internal partial class VogenEfCoreConverter;
