using System.Diagnostics.CodeAnalysis;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EStore.ApiService.Persistence;

[ExcludeFromCodeCoverage]
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string ConnStrEnvVarName = "ConnectionStrings__db";

    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnStrEnvVarName) ??
            throw new InvalidOperationException(
                "The database connection string is not configured. " +
                $"Configure the environment variable '{ConnStrEnvVarName}'.");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder
            .UseNpgsql(
                connectionString,
                npgsql =>
                {
                    npgsql.MigrationsHistoryTable(DbConstants.MigrationHistoryTableName);
                    npgsql.SetPostgresVersion(18, 0);
                    npgsql.UseNodaTime();
                }
            )
            .UseSnakeCaseNamingConvention();

        return new AppDbContext(optionsBuilder.Options);
    }
}
