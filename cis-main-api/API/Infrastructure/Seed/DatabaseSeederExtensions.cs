using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace API.Infrastructure.Seed;

// Extension methods for registering and running the database seeder
public static class DatabaseSeederExtensions
{
    public static IServiceCollection AddDatabaseSeeder(
        this IServiceCollection services,
        Action<DatabaseSeedOptions>? configure = null)
    {
        var options = new DatabaseSeedOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);

        services.AddTransient<IDatabaseSeeder, DatabaseSeeder>();

        return services;
    }

    public static async Task RunDatabaseSeederAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var seeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseSeeder>>();

        try
        {
            await seeder.EnsureAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex,
                "Database seeder failed. The application cannot start without a valid database.");
            throw;
        }
    }
}