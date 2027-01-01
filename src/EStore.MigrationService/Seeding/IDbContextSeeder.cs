using EStore.ApiService.Persistence;

namespace EStore.MigrationService.Seeding;

public interface IDbContextSeeder
{
    int Order { get; }

    Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default);
}
