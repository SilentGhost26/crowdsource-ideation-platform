namespace API.Infrastructure.Seed;

public sealed class DatabaseSeedOptions
{
    public const string SectionName = "DatabaseSeed";

    // Docker name
    public string ContainerName { get; set; } = "sd3db";

    // MySQL config
    public int HostPort { get; set; } = 3307;
    public string RootPassword { get; set; } = "sd5";
    public string DatabaseName { get; set; } = "sd3";

    // Delay
    public int ContainerStartDelayMs { get; set; } = 5000;
    public int ConnectionRetries { get; set; } = 10;
    public int RetryDelayMs { get; set; } = 2000;
}