using System.Diagnostics;

using EStore.ApiService.Persistence;

using Microsoft.EntityFrameworkCore;

namespace EStore.MigrationService;

public sealed class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime applicationLifetime,
    ILogger<Worker> logger) : BackgroundService
{
    public const string ActivitySourceName = "Migrations";
    private static readonly ActivitySource ActivitySource = new(ActivitySourceName);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var activity = ActivitySource.StartActivity("Migrating database", ActivityKind.Client);

        try
        {
            await using var scope = serviceProvider.CreateAsyncScope();

            var appDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await RunMigrationsAsync(appDbContext, stoppingToken);
        }
        catch (Exception ex)
        {
            activity?.AddException(ex);
            logger.LogError(ex, "An error occurred while migrating the database.");
            Environment.ExitCode = 1;
            throw;
        }
        finally
        {
            applicationLifetime.StopApplication();
        }
    }

    private async Task RunMigrationsAsync<TDbContext>(
        TDbContext dbContext, CancellationToken stoppingToken) where TDbContext : DbContext
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Starting database migrations {DbContextName}...",
                typeof(TDbContext).Name
            );
        }

        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () => await dbContext.Database.MigrateAsync(stoppingToken));

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Database migrations {DbContextName} completed successfully.",
                typeof(TDbContext).Name
            );
        }
    }
}
