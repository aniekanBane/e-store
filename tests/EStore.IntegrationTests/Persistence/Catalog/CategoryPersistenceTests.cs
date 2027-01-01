using EStore.ApiService.Domain.Catalog;
using EStore.ApiService.Domain.Catalog.Categories;
using EStore.TestHelpers.DataGenerators.Builders.Catalog;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace EStore.IntegrationTests.Persistence.Catalog;

[Collection(DatabaseCollection.Name)]
public sealed class CategoryPersistenceTests(DatabaseTestFixture fixture) : IAsyncLifetime
{
    public async ValueTask InitializeAsync() => await fixture.ResetDatabaseAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task SaveAndReload_PersistsRootAndChildCategoryWithValueObjects()
    {
        var ct = TestContext.Current.CancellationToken;
        var banner = new CategoryBannerImage(
            "/images/electronics-banner.jpg",
            "/images/electronics-banner-mobile.jpg",
            "Electronics banner"
        );
        var seo = new SeoMetadata(
            "electronics",
            "Electronics | EStore",
            "Shop electronics and audio gear.",
            "/images/electronics-social.jpg"
        );

        var parent = CategoryBuilder.Create()
            .WithName("Electronics")
            .WithDescription("Audio and tech essentials")
            .WithBannerImage(banner)
            .WithSeoMetadata(seo)
            .Build();

        var child = CategoryBuilder.Create()
            .WithName("Headphones")
            .WithDescription(null)
            .WithBannerImage(null)
            .WithParentCategoryId(parent.Id)
            .WithSeoMetadata(new SeoMetadata("electronics/headphones"))
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Category>().AddRange(parent, child);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var readDb = fixture.CreateDbContext();
        var loadedParent = await readDb.Set<Category>()
            .SingleAsync(c => c.Id == parent.Id, ct);
        var loadedChild = await readDb.Set<Category>()
            .SingleAsync(c => c.Id == child.Id, ct);

        Assert.Equal(parent.Id, loadedParent.Id);
        Assert.Equal("Electronics", loadedParent.Name);
        Assert.Equal("Audio and tech essentials", loadedParent.Description);
        Assert.True(loadedParent.Visible);
        Assert.True(loadedParent.Enabled);
        Assert.True(loadedParent.IsRootCategory);
        Assert.Equal(banner, loadedParent.BannerImage);
        Assert.Equal(seo, loadedParent.SeoMetadata);

        Assert.Equal(child.Id, loadedChild.Id);
        Assert.Equal(parent.Id, loadedChild.ParentCategoryId);
        Assert.False(loadedChild.IsRootCategory);
        Assert.Null(loadedChild.Description);
        Assert.Null(loadedChild.BannerImage);
        Assert.Equal("electronics/headphones", loadedChild.SeoMetadata.Slug);
    }

    [Theory]
    [InlineData("ELECTRONICS")]
    [InlineData("électronics")]
    [InlineData("ÉLÈCTRONICS")]
    public async Task Save_DuplicateNameIgnoringCaseAndAccent_ThrowsUniqueViolation(string duplicateName)
    {
        var ct = TestContext.Current.CancellationToken;

        var first = CategoryBuilder.Create()
            .WithName("Electronics")
            .WithSeoMetadata(new SeoMetadata("electronics"))
            .Build();
        var duplicate = CategoryBuilder.Create()
            .WithName(duplicateName)
            .WithSeoMetadata(new SeoMetadata("electronics-duplicate"))
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Category>().Add(first);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var duplicateDb = fixture.CreateDbContext();
        duplicateDb.Set<Category>().Add(duplicate);

        var ex = await Assert.ThrowsAsync<DbUpdateException>(
            () => duplicateDb.SaveChangesAsync(ct)
        );
        var pgEx = Assert.IsType<PostgresException>(ex.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pgEx.SqlState);
    }

    [Fact]
    public async Task DeleteParentWithChild_ThrowsForeignKeyViolation()
    {
        var ct = TestContext.Current.CancellationToken;

        var parent = CategoryBuilder.Create()
            .UseSeed(1)
            .Build();
        var child = CategoryBuilder.Create()
            .UseSeed(2)
            .WithParentCategoryId(parent.Id)
            .Build();

        await using (var writeDb = fixture.CreateDbContext())
        {
            writeDb.Set<Category>().AddRange(parent, child);
            await writeDb.SaveChangesAsync(ct);
        }

        await using var deleteDb = fixture.CreateDbContext();
        var trackedParent = await deleteDb.Set<Category>()
            .SingleAsync(c => c.Id == parent.Id, ct);
        deleteDb.Set<Category>().Remove(trackedParent);

        var ex = await Assert.ThrowsAsync<DbUpdateException>(
            () => deleteDb.SaveChangesAsync(ct)
        );
        var pgEx = Assert.IsType<PostgresException>(ex.InnerException);
        Assert.Equal(PostgresErrorCodes.RestrictViolation, pgEx.SqlState);
    }

    [Fact]
    public async Task ConcurrentUpdate_ThrowsDbUpdateConcurrencyException()
    {
        var ct = TestContext.Current.CancellationToken;

        var category = CategoryBuilder.Create().UseSeed(1).Build();

        await using (var setupDb = fixture.CreateDbContext())
        {
            setupDb.Set<Category>().Add(category);
            await setupDb.SaveChangesAsync(ct);
        }

        await using var db1 = fixture.CreateDbContext();
        await using var db2 = fixture.CreateDbContext();

        var first = await db1.Set<Category>().SingleAsync(c => c.Id == category.Id, ct);
        var second = await db2.Set<Category>().SingleAsync(c => c.Id == category.Id, ct);

        first.Rename("Updated First");
        await db1.SaveChangesAsync(ct);

        second.Rename("Updated Second");
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => db2.SaveChangesAsync(ct)
        );
    }
}
