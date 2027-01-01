using EStore.ApiService.Domain.Catalog.Categories;
using EStore.ApiService.Domain.Catalog.Products;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

using Microsoft.EntityFrameworkCore;

using NodaTime;

namespace EStore.IntegrationTests.Persistence.Catalog;

[Collection(DatabaseCollection.Name)]
public sealed class CatalogQueryFilterTests(DatabaseTestFixture fixture) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await fixture.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Categories_QueryFilters_FilterActiveAndVisibleAsExpected()
    {
        var ct = TestContext.Current.CancellationToken;

        var activeVisible = CategoryBuilder.Create().UseSeed(1).WithEnabled(true).WithVisibility(true).Build();
        var activeHidden = CategoryBuilder.Create().UseSeed(2).WithEnabled(true).WithVisibility(false).Build();
        var disabledHidden = CategoryBuilder.Create().UseSeed(3).WithEnabled(false).WithVisibility(false).Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Category>().AddRange(activeVisible, activeHidden, disabledHidden);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var readDb = fixture.CreateDbContext();

        var defaultResults = await readDb.Set<Category>().ToListAsync(ct);
        var defaultCategory = Assert.Single(defaultResults);
        Assert.Equal(activeVisible.Id, defaultCategory.Id);
        Assert.DoesNotContain(defaultResults, c => c.Id == activeHidden.Id);
        Assert.DoesNotContain(defaultResults, c => c.Id == disabledHidden.Id);

        var activeOnly = await readDb.Set<Category>()
            .IgnoreQueryFilters(["VisibleCategories"])
            .ToListAsync(ct);
        Assert.Equal(2, activeOnly.Count);
        Assert.Contains(activeOnly, c => c.Id == activeVisible.Id);
        Assert.Contains(activeOnly, c => c.Id == activeHidden.Id);
        Assert.DoesNotContain(activeOnly, c => c.Id == disabledHidden.Id);

        var allResults = await readDb.Set<Category>()
            .IgnoreQueryFilters()
            .ToListAsync(ct);
        Assert.Equal(3, allResults.Count);
        Assert.Contains(allResults, c => c.Id == activeVisible.Id);
        Assert.Contains(allResults, c => c.Id == activeHidden.Id);
        Assert.Contains(allResults, c => c.Id == disabledHidden.Id);
    }

    [Fact]
    public async Task Products_QueryFilters_FilterActiveAndPublishedAsExpected()
    {
        var ct = TestContext.Current.CancellationToken;
        var publishAt = Instant.FromUtc(2027, 6, 15, 12, 0);

        var published = ProductBuilder.Create()
            .UseSeed(1)
            .WithEnabled(true)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Published, null))
            .Build();
        var hidden = ProductBuilder.Create()
            .UseSeed(2)
            .WithEnabled(true)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Hidden, null))
            .Build();
        var scheduled = ProductBuilder.Create()
            .UseSeed(3)
            .WithEnabled(true)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Scheduled, publishAt))
            .Build();
        var disabled = ProductBuilder.Create()
            .UseSeed(4)
            .WithEnabled(false)
            .WithVisibility(new ProductVisibility(ProductVisibilityStatus.Hidden, null))
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Product>().AddRange(published, hidden, scheduled, disabled);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var readDb = fixture.CreateDbContext();

        var defaultResults = await readDb.Set<Product>().ToListAsync(ct);
        var item = Assert.Single(defaultResults);
        Assert.Equal(published.Id, item.Id);
        Assert.DoesNotContain(defaultResults, p => p.Id == hidden.Id);
        Assert.DoesNotContain(defaultResults, p => p.Id == scheduled.Id);
        Assert.DoesNotContain(defaultResults, p => p.Id == disabled.Id);

        var activeOnly = await readDb.Set<Product>()
            .IgnoreQueryFilters(["VisibleProducts"])
            .ToListAsync(ct);
        Assert.Equal(3, activeOnly.Count);
        Assert.Contains(activeOnly, p => p.Id == published.Id);
        Assert.Contains(activeOnly, p => p.Id == hidden.Id);
        Assert.Contains(activeOnly, p => p.Id == scheduled.Id);
        Assert.DoesNotContain(activeOnly, p => p.Id == disabled.Id);

        var allResults = await readDb.Set<Product>()
            .IgnoreQueryFilters()
            .ToListAsync(ct);
        Assert.Equal(4, allResults.Count);
        Assert.Contains(allResults, p => p.Id == published.Id);
        Assert.Contains(allResults, p => p.Id == hidden.Id);
        Assert.Contains(allResults, p => p.Id == scheduled.Id);
        Assert.Contains(allResults, p => p.Id == disabled.Id);
    }
}
