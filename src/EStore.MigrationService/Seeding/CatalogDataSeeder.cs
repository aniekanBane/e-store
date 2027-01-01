using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Persistence;

using Microsoft.EntityFrameworkCore;

using NodaTime;

namespace EStore.MigrationService.Seeding;

internal sealed class CatalogDataSeeder(
    TimeProvider timeProvider,
    ILogger<CatalogDataSeeder> logger) : IDbContextSeeder
{
    public int Order => 0;

    public async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var now = Instant.FromDateTimeOffset(timeProvider.GetUtcNow());

        var categoriesResult = await SeedCategoriesAsync(dbContext, cancellationToken);
        var productsResult = await SeedProductsAsync(
            dbContext,
            categoriesResult.BySlug,
            now,
            cancellationToken
        );
        var relatedAdded = SeedRelatedProducts(productsResult.BySku);

        await dbContext.SaveChangesAsync(cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Catalog seeding complete: added {AddedCategories} categories ({TotalCategories} total), " +
                "{AddedProducts} products ({TotalProducts} total), and {AddedRelated} related links.",
                categoriesResult.Added,
                categoriesResult.BySlug.Count,
                productsResult.Added,
                productsResult.BySku.Count,
                relatedAdded
            );
        }
    }

    private static async Task<(Dictionary<string, Category> BySlug, int Added)> SeedCategoriesAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var categories = dbContext.Set<Category>();

        var existingCategories = await categories
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);

        var bySlug = existingCategories.ToDictionary(
            c => c.SeoMetadata.Slug,
            StringComparer.OrdinalIgnoreCase
        );

        var added = 0;

        // Insert roots first, then children so ParentCategoryId always resolves.
        var orderedSeeds = CatalogSeedData.Categories
            .OrderBy(c => c.ParentSlug is not null);

        foreach (var seed in orderedSeeds)
        {
            if (bySlug.ContainsKey(seed.SeoMetadata.Slug)) continue;

            CategoryId? parentId = null;
            if (seed.ParentSlug is not null)
            {
                if (!bySlug.TryGetValue(seed.ParentSlug, out var parent))
                {
                    throw new InvalidOperationException(
                        $"Parent category '{seed.ParentSlug}' for '{seed.SeoMetadata.Slug}' was not found."
                    );
                }

                parentId = parent.Id;
            }

            var category = new Category(
                name: seed.Name,
                description: seed.Description,
                visible: seed.Visible,
                enabled: seed.Enabled,
                seoMetadata: seed.SeoMetadata,
                bannerImage: seed.BannerImage,
                parentCategoryId: parentId
            );

            categories.Add(category);
            bySlug[seed.SeoMetadata.Slug] = category;
            added++;
        }

        return (bySlug, added);
    }

    private static async Task<(Dictionary<string, Product> BySku, int Added)> SeedProductsAsync(
        AppDbContext dbContext,
        IReadOnlyDictionary<string, Category> categoriesBySlug,
        Instant now,
        CancellationToken cancellationToken)
    {
        var products = dbContext.Set<Product>();

        var existingProducts = await products
            .IgnoreQueryFilters()
            .Include(p => p.RelatedProducts)
            .ToListAsync(cancellationToken);

        var bySku = existingProducts.ToDictionary(
            p => p.Sku.Value,
            StringComparer.OrdinalIgnoreCase
        );

        var added = 0;

        foreach (var seed in CatalogSeedData.Products)
        {
            if (bySku.ContainsKey(seed.Sku)) continue;

            var publishAt = seed.VisibilityStatus == ProductVisibilityStatus.Scheduled
                ? now.Plus(seed.PublishOffset ?? Duration.FromDays(7))
                : (Instant?)null;

            var product = new Product(new ProductEntryParameters
            {
                Name = seed.Name,
                Description = seed.Description,
                Sku = new ProductSku(seed.Sku),
                StockQuantity = seed.StockQuantity,
                Pricing = seed.Pricing,
                Visibility = new ProductVisibility(seed.VisibilityStatus, publishAt),
                Featured = seed.Featured,
                RelatedProductsEnabled = seed.RelatedProductsEnabled,
                Enabled = seed.Enabled,
                SeoMetadata = seed.SeoMetadata,
            });

            string? featuredLocation = null;
            foreach (var image in seed.Images)
            {
                product.AddImage(new ProductImage(image.Location, image.AltText));
                if (image.IsFeatured)
                    featuredLocation = image.Location;
            }

            if (featuredLocation is not null)
                product.SetFeaturedImageLocation(featuredLocation);

            foreach (var categorySlug in seed.CategorySlugs)
            {
                if (!categoriesBySlug.TryGetValue(categorySlug, out var category))
                {
                    throw new InvalidOperationException(
                        $"Category '{categorySlug}' for product '{seed.Sku}' was not found."
                    );
                }

                product.AddToCategory(category.Id);
            }

            products.Add(product);
            bySku[seed.Sku] = product;
            added++;
        }

        return (bySku, added);
    }

    private static int SeedRelatedProducts(IReadOnlyDictionary<string, Product> productsBySku)
    {
        var added = 0;

        foreach (var link in CatalogSeedData.RelatedProducts)
        {
            if (!productsBySku.TryGetValue(link.SourceSku, out var source)) continue;
            if (!productsBySku.TryGetValue(link.TargetSku, out var target)) continue;

            var beforeCount = source.RelatedProducts.Count;
            source.AddRelatedProduct(target.Id, link.RelationshipType);
            if (source.RelatedProducts.Count > beforeCount)
                added++;
        }

        return added;
    }
}
