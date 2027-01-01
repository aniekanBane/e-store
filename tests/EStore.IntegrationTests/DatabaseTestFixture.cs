using EStore.ApiService.Persistence;
using EStore.ApiService.Persistence.Interceptors;
using EStore.Common.Security;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using Respawn;

using Testcontainers.PostgreSql;

namespace EStore.IntegrationTests;

[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<DatabaseTestFixture>
{
    public const string Name = "PostgreSQL";
}

public sealed class DatabaseTestFixture : IAsyncLifetime
{
    private const string DefaultImage = "postgres:18-alpine";
    private const string DefaultDbName = "estore_testdb";

    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder(DefaultImage)
            .WithDatabase(DefaultDbName)
            .Build();

    private Respawner? _respawner;

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();

        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(
            connection,
            new RespawnerOptions
            {
                DbAdapter = DbAdapter.Postgres,
                SchemasToInclude = [AppDbContext.Schema],
            }
        );
    }

    public AppDbContext CreateDbContext(
        ICurrentUserContext? userContext = null,
        TimeProvider? timeProvider = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(
                ConnectionString,
                npgsql =>
                {
                    npgsql.MigrationsHistoryTable(DbConstants.MigrationHistoryTableName);
                    npgsql.SetPostgresVersion(18, 0);
                    npgsql.UseNodaTime();
                }
            )
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(
                new AuditableEntitySaveInterceptor(
                    userContext ?? new TestUserContext("integration-test"),
                    timeProvider ?? TimeProvider.System
                )
            )
            .Options;

        return new AppDbContext(options);
    }

    public async Task ResetDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await _respawner!.ResetAsync(connection);
    }

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();
}

internal sealed class TestUserContext(
    string? userId,
    bool isAuthenticated = true,
    string? userName = null) : ICurrentUserContext
{
    public UserContext CurrentUser { get; } = new(
        IsAuthenticated: isAuthenticated,
        UserId: userId,
        UserName: userName ?? userId,
        DisplayName: userId
    );
}
