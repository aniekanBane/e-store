using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.ApiService.Domain.Shared.Enums;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

using Microsoft.EntityFrameworkCore;

using NodaTime;

using Npgsql;

namespace EStore.IntegrationTests.Persistence.Catalog;

[Collection(DatabaseCollection.Name)]
public sealed class ProductPersistenceTests(DatabaseTestFixture fixture) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await fixture.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task SaveAndReload_PersistsFullProductAggregateWithAssociations()
    {
        var ct = TestContext.Current.CancellationToken;
        var publishAt = Instant.FromUtc(2027, 6, 15, 12, 0);

        var categoryA = CategoryBuilder.Create().UseSeed(1).Build();
        var categoryB = CategoryBuilder.Create().UseSeed(2).Build();

        var targetSimilar = ProductBuilder.Create().UseSeed(10).Build();
        var targetBundle = ProductBuilder.Create().UseSeed(11).Build();
        var targetAccessory = ProductBuilder.Create().UseSeed(12).Build();
        var targetReplacement = ProductBuilder.Create().UseSeed(13).Build();

        var image1 = new ProductImage("/images/products/p1-1.jpg", "Front view");
        var image2 = new ProductImage("/images/products/p1-2.jpg", "Side view");
        var seo = new SeoMetadata(
            "wireless-headphones",
            "Wireless Headphones",
            "Adaptive noise cancellation",
            "/images/products/p1-social.jpg"
        );

        var product = ProductBuilder.Create()
            .WithName("Wireless Headphones")
            .WithDescription("Over-ear ANC headphones")
            .WithSku(new ProductSku("ELC-AUD-0001"))
            .WithStockQuantity(25)
            .WithPricing(new ProductPricing(Currency.USD, 299.99m, 249.99m))
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Scheduled, publishAt))
            .WithSeoMetadata(seo)
            .WithFeatured(true)
            .WithRelatedProductsEnabled(true)
            .WithImage(image1)
            .WithImage(image2, featured: true)
            .WithCategoryIds(categoryA.Id, categoryB.Id)
            .WithRelatedProduct(targetSimilar.Id, ProductRelationshipType.Similar)
            .WithRelatedProduct(targetBundle.Id, ProductRelationshipType.Bundle)
            .WithRelatedProduct(targetAccessory.Id, ProductRelationshipType.Accessory)
            .WithRelatedProduct(targetReplacement.Id, ProductRelationshipType.Replacement)
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Category>().AddRange(categoryA, categoryB);
            writeDb.Set<Product>().AddRange(
                targetSimilar, targetBundle, targetAccessory, targetReplacement, product
            );
            await writeDb.SaveChangesAsync(ct);
        }

        await using var readDb = fixture.CreateDbContext();
        var loaded = await readDb.Set<Product>()
            .IgnoreQueryFilters()
            .Include(p => p.Categories)
            .Include(p => p.RelatedProducts)
            .SingleAsync(p => p.Id == product.Id, ct);

        Assert.Equal(product.Id, loaded.Id);
        Assert.Equal("Wireless Headphones", loaded.Name);
        Assert.Equal("Over-ear ANC headphones", loaded.Description);
        Assert.Equal(new ProductSku("ELC-AUD-0001"), loaded.Sku);
        Assert.Equal(25, loaded.StockQuantity);
        Assert.Equal(Currency.USD, loaded.Pricing.UnitPrice.Currency);
        Assert.Equal(299.99m, loaded.Pricing.UnitPrice.Amount);
        Assert.NotNull(loaded.Pricing.SalePrice);
        Assert.Equal(Currency.USD, loaded.Pricing.SalePrice.Currency);
        Assert.Equal(249.99m, loaded.Pricing.SalePrice.Amount);
        Assert.Equal(ProductVisibilityStatus.Scheduled, loaded.Visibility.Status);
        Assert.Equal(publishAt, loaded.Visibility.PublishAt);
        Assert.Equal(seo, loaded.SeoMetadata);
        Assert.True(loaded.Featured);
        Assert.True(loaded.RelatedProductsEnabled);
        Assert.Equal(image2.Location, loaded.FeaturedImageLocation);
        Assert.Equal(2, loaded.Images.Count);
        Assert.Contains(loaded.Images, i => i == image1);
        Assert.Contains(loaded.Images, i => i == image2);
        Assert.Equal(2, loaded.Categories.Count);
        Assert.Contains(loaded.Categories, c => c.CategoryId == categoryA.Id);
        Assert.Contains(loaded.Categories, c => c.CategoryId == categoryB.Id);
        Assert.Equal(4, loaded.RelatedProducts.Count);
        Assert.Contains(loaded.RelatedProducts, rp => rp.TargetProductId == targetSimilar.Id && rp.RelationshipType == ProductRelationshipType.Similar);
        Assert.Contains(loaded.RelatedProducts, rp => rp.TargetProductId == targetBundle.Id && rp.RelationshipType == ProductRelationshipType.Bundle);
        Assert.Contains(loaded.RelatedProducts, rp => rp.TargetProductId == targetAccessory.Id && rp.RelationshipType == ProductRelationshipType.Accessory);
        Assert.Contains(loaded.RelatedProducts, rp => rp.TargetProductId == targetReplacement.Id && rp.RelationshipType == ProductRelationshipType.Replacement);
    }

    [Theory]
    [InlineData("CAFE MUG")]
    [InlineData("café mug")]
    public async Task Save_DuplicateNameIgnoringCaseAndAccent_ThrowsUniqueViolation(string duplicateName)
    {
        var ct = TestContext.Current.CancellationToken;

        var first = ProductBuilder.Create()
            .UseSeed(1)
            .WithName("Cafe Mug")
            .Build();
        var duplicate = ProductBuilder.Create()
            .UseSeed(2)
            .WithName(duplicateName)
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Product>().Add(first);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var duplicateDb = fixture.CreateDbContext();
        duplicateDb.Set<Product>().Add(duplicate);

        var ex = await Assert.ThrowsAsync<DbUpdateException>(
            () => duplicateDb.SaveChangesAsync(ct)
        );
        var pgEx = Assert.IsType<PostgresException>(ex.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pgEx.SqlState);
    }

    [Fact]
    public async Task Save_DuplicateSku_ThrowsUniqueViolation()
    {
        var ct = TestContext.Current.CancellationToken;

        var first = ProductBuilder.Create()
            .UseSeed(1)
            .WithSku(new ProductSku("DUP-SKU-0001"))
            .Build();
        var duplicate = ProductBuilder.Create()
            .UseSeed(2)
            .WithSku(new ProductSku("DUP-SKU-0001"))
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Product>().Add(first);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var duplicateDb = fixture.CreateDbContext();
        duplicateDb.Set<Product>().Add(duplicate);

        var ex = await Assert.ThrowsAsync<DbUpdateException>(
            () => duplicateDb.SaveChangesAsync(ct)
        );
        var pgEx = Assert.IsType<PostgresException>(ex.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pgEx.SqlState);
    }

    [Fact]
    public async Task Save_DuplicateImageLocationForSameProduct_ThrowsUniqueViolation()
    {
        var ct = TestContext.Current.CancellationToken;

        var product = ProductBuilder.Create()
            .UseSeed(1)
            .WithImage(new ProductImage("/images/dup.jpg", "Original"))
            .Build();

        await using (var setupDb = fixture.CreateDbContext())
        {
            setupDb.Set<Product>().Add(product);
            await setupDb.SaveChangesAsync(ct);
        }

        await using var rawDb = fixture.CreateDbContext();
        var pgEx = await Assert.ThrowsAsync<PostgresException>(() =>
            rawDb.Database.ExecuteSqlInterpolatedAsync(
                $"""
                INSERT INTO app.product_images (product_id, location, alt_text)
                VALUES ({product.Id.Value}, {"/images/dup.jpg"}, {"Duplicate"})
                """,
                ct
            )
        );
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pgEx.SqlState);
        Assert.Equal("ix_product_images_product_id_location", pgEx.ConstraintName);
    }

    [Fact]
    public async Task DeleteProduct_CascadesRelatedProducts()
    {
        var ct = TestContext.Current.CancellationToken;

        var source = ProductBuilder.Create().UseSeed(1).Build();
        var target = ProductBuilder.Create().UseSeed(2).Build();
        source.AddRelatedProduct(target.Id, ProductRelationshipType.Similar);

        await using (var setupDb = fixture.CreateDbContext())
        {
            setupDb.Set<Product>().AddRange(source, target);
            await setupDb.SaveChangesAsync(ct);
        }

        await using (var deleteDb = fixture.CreateDbContext())
        {
            var trackedTarget = await deleteDb.Set<Product>()
                .IgnoreQueryFilters()
                .SingleAsync(p => p.Id == target.Id, ct);
            deleteDb.Set<Product>().Remove(trackedTarget);
            await deleteDb.SaveChangesAsync(ct);
        }

        await using var verifyDb = fixture.CreateDbContext();
        var remainingLinks = await verifyDb.Set<RelatedProduct>()
            .Where(rp => rp.TargetProductId == target.Id)
            .ToListAsync(ct);
        Assert.Empty(remainingLinks);
    }

    [Fact]
    public async Task ConcurrentUpdate_ThrowsDbUpdateConcurrencyException()
    {
        var ct = TestContext.Current.CancellationToken;

        var product = ProductBuilder.Create().UseSeed(1).Build();

        await using (var setupDb = fixture.CreateDbContext())
        {
            setupDb.Set<Product>().Add(product);
            await setupDb.SaveChangesAsync(ct);
        }

        await using var db1 = fixture.CreateDbContext();
        await using var db2 = fixture.CreateDbContext();

        var first = await db1.Set<Product>().IgnoreQueryFilters().SingleAsync(p => p.Id == product.Id, ct);
        var second = await db2.Set<Product>().IgnoreQueryFilters().SingleAsync(p => p.Id == product.Id, ct);

        first.Rename("Updated First");
        await db1.SaveChangesAsync(ct);

        second.Rename("Updated Second");
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => db2.SaveChangesAsync(ct)
        );
    }
}
