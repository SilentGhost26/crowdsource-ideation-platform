namespace API.Infrastructure.Seed;

// ISP 
public interface IDatabaseSeeder
{
    /// <summary>
    /// Ensures the Docker container is running, the database exists,
    /// all tables are created, and seed data is present.
    ///
    /// This operation is idempotent: safe to call on every startup.
    /// </summary>
    Task EnsureAsync(CancellationToken cancellationToken = default);
}