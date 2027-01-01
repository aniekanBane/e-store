using EStore.ApiService.Domain.Shared;
using EStore.ApiService.Persistence.Interceptors;
using EStore.Common.Security;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

using NodaTime;

namespace EStore.IntegrationTests.Persistence.Interceptors;

[Collection(DatabaseCollection.Name)]
public sealed class AuditableEntitySaveInterceptorTests(DatabaseTestFixture fixture) : IAsyncLifetime
{
    private const string TestSchema = "audit_test";

    public async ValueTask InitializeAsync()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = CreateAuditDbContext();

        var schemaExists = await db.Database
            .SqlQueryRaw<int>(
                $"SELECT 1 AS \"Value\" FROM information_schema.tables WHERE table_schema = '{TestSchema}' AND table_name = 'test_auditable_entities'"
            )
            .AnyAsync(ct);

        if (!schemaExists)
        {
            await db.Database.ExecuteSqlRawAsync($"CREATE SCHEMA IF NOT EXISTS {TestSchema};", ct);
            var creator = db.GetService<IRelationalDatabaseCreator>();
            await creator.CreateTablesAsync(ct);
        }
        else
        {
            await db.Database.ExecuteSqlRawAsync(
                $"TRUNCATE {TestSchema}.test_owned_details, {TestSchema}.test_auditable_entities CASCADE;",
                ct
            );
        }
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task OnInsert_SetsCreatedAndLastModifiedAuditFields()
    {
        var ct = TestContext.Current.CancellationToken;
        var createdAt = Instant.FromUtc(2027, 1, 10, 8, 30);
        var entity = new TestAuditableEntity(Guid.CreateVersion7(), "Initial");

        await using (var db = CreateAuditDbContext(
            new TestUserContext("user-creator"),
            new FixedTimeProvider(createdAt.ToDateTimeOffset())))
        {
            db.Entities.Add(entity);
            await db.SaveChangesAsync(ct);
        }

        await using var readDb = CreateAuditDbContext();
        var loaded = await readDb.Entities.SingleAsync(e => e.Id == entity.Id, ct);

        Assert.Equal(createdAt, loaded.CreatedAt);
        Assert.Equal("user-creator", loaded.CreatedBy);
        Assert.Equal(createdAt, loaded.LastModifiedAt);
        Assert.Equal("user-creator", loaded.LastModifiedBy);
    }

    [Fact]
    public async Task OnModify_UpdatesOnlyLastModifiedAuditFields()
    {
        var ct = TestContext.Current.CancellationToken;
        var createdAt = Instant.FromUtc(2027, 1, 10, 8, 30);
        var modifiedAt = Instant.FromUtc(2027, 1, 12, 14, 15);
        var entity = new TestAuditableEntity(Guid.CreateVersion7(), "Original");

        await using (var createDb = CreateAuditDbContext(
            new TestUserContext("creator"),
            new FixedTimeProvider(createdAt.ToDateTimeOffset())))
        {
            createDb.Entities.Add(entity);
            await createDb.SaveChangesAsync(ct);
        }

        await using (var updateDb = CreateAuditDbContext(
            new TestUserContext("editor"),
            new FixedTimeProvider(modifiedAt.ToDateTimeOffset())))
        {
            var tracked = await updateDb.Entities.SingleAsync(e => e.Id == entity.Id, ct);
            tracked.SetName("Updated");
            await updateDb.SaveChangesAsync(ct);
        }

        await using var readDb = CreateAuditDbContext();
        var loaded = await readDb.Entities.SingleAsync(e => e.Id == entity.Id, ct);

        Assert.Equal(createdAt, loaded.CreatedAt);
        Assert.Equal("creator", loaded.CreatedBy);
        Assert.Equal(modifiedAt, loaded.LastModifiedAt);
        Assert.Equal("editor", loaded.LastModifiedBy);
    }

    [Fact]
    public async Task OnOwnedEntityChange_UpdatesParentLastModifiedAuditFields()
    {
        var ct = TestContext.Current.CancellationToken;
        var createdAt = Instant.FromUtc(2027, 2, 1, 9, 0);
        var modifiedAt = Instant.FromUtc(2027, 2, 2, 11, 0);
        var entity = new TestAuditableEntity(Guid.CreateVersion7(), "With Detail", "Initial Note");

        await using (var createDb = CreateAuditDbContext(
            new TestUserContext("creator"),
            new FixedTimeProvider(createdAt.ToDateTimeOffset())))
        {
            createDb.Entities.Add(entity);
            await createDb.SaveChangesAsync(ct);
        }

        await using (var updateDb = CreateAuditDbContext(
            new TestUserContext("detail-editor"),
            new FixedTimeProvider(modifiedAt.ToDateTimeOffset())))
        {
            var tracked = await updateDb.Entities.SingleAsync(e => e.Id == entity.Id, ct);
            tracked.SetDetail("Updated Note");
            await updateDb.SaveChangesAsync(ct);
        }

        await using var readDb = CreateAuditDbContext();
        var loaded = await readDb.Entities.SingleAsync(e => e.Id == entity.Id, ct);

        Assert.Equal(createdAt, loaded.CreatedAt);
        Assert.Equal("creator", loaded.CreatedBy);
        Assert.Equal(modifiedAt, loaded.LastModifiedAt);
        Assert.Equal("detail-editor", loaded.LastModifiedBy);
        Assert.Equal("Updated Note", loaded.Detail?.Note);
    }

    [Fact]
    public async Task WhenUserIdIsNull_FallsBackToSystem()
    {
        var ct = TestContext.Current.CancellationToken;
        var now = Instant.FromUtc(2027, 3, 1, 10, 0);
        var entity = new TestAuditableEntity(Guid.CreateVersion7(), "Anonymous");

        await using (var db = CreateAuditDbContext(
            new TestUserContext(userId: null, isAuthenticated: false),
            new FixedTimeProvider(now.ToDateTimeOffset())))
        {
            db.Entities.Add(entity);
            await db.SaveChangesAsync(ct);
        }

        await using var readDb = CreateAuditDbContext();
        var loaded = await readDb.Entities.SingleAsync(e => e.Id == entity.Id, ct);

        Assert.Equal("system", loaded.CreatedBy);
        Assert.Equal("system", loaded.LastModifiedBy);
    }

    private TestAuditDbContext CreateAuditDbContext(
        ICurrentUserContext? userContext = null,
        TimeProvider? timeProvider = null)
    {
        var options = new DbContextOptionsBuilder<TestAuditDbContext>()
            .UseNpgsql(
                fixture.ConnectionString,
                npgsql => npgsql.SetPostgresVersion(18, 0).UseNodaTime()
            )
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(
                new AuditableEntitySaveInterceptor(
                    userContext ?? new TestUserContext("integration-test"),
                    timeProvider ?? TimeProvider.System
                )
            )
            .Options;

        return new TestAuditDbContext(options);
    }

    private sealed class TestAuditDbContext(DbContextOptions<TestAuditDbContext> options) : DbContext(options)
    {
        public DbSet<TestAuditableEntity> Entities => Set<TestAuditableEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(TestSchema);

            modelBuilder.Entity<TestAuditableEntity>(b =>
            {
                b.ToTable("test_auditable_entities");
                b.HasKey(e => e.Id);
                b.Property(e => e.Id).ValueGeneratedNever();
                b.Property(e => e.Name).IsRequired().HasMaxLength(100);
                b.Property(e => e.CreatedAt).IsRequired();
                b.Property(e => e.CreatedBy).IsRequired().HasMaxLength(64);
                b.Property(e => e.LastModifiedAt).IsRequired();
                b.Property(e => e.LastModifiedBy).IsRequired().HasMaxLength(64);
                b.OwnsOne(e => e.Detail, owned =>
                {
                    owned.ToTable("test_owned_details");
                    owned.Property(d => d.Note).IsRequired().HasMaxLength(200);
                });
            });
        }
    }

    private sealed class TestAuditableEntity : AuditableEntity<Guid>
    {
        public TestAuditableEntity(Guid id, string name, string? note = null)
        {
            Id = id;
            Name = name;
            Detail = note is null ? null : new TestOwnedDetail(note);
        }

        private TestAuditableEntity() { }

        public string Name { get; private set; } = null!;

        public TestOwnedDetail? Detail { get; private set; }

        public void SetName(string name) => Name = name;

        public void SetDetail(string note) => Detail = new TestOwnedDetail(note);
    }

    private sealed class TestOwnedDetail(string note)
    {
        public string Note { get; private set; } = note;
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
