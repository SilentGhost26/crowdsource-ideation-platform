using API.Infrastructure.Seed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Test.Infrastructure.Seed;

public sealed class DatabaseSeederExtensionsTests
{

    [Fact]
    public void AddDatabaseSeeder_WithoutConfigure_ShouldRegisterDefaults()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDatabaseSeeder();
        var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<DatabaseSeedOptions>();
        Assert.Equal("sd3db", options.ContainerName);
        Assert.Equal(3307, options.HostPort);
        Assert.Equal("sd5", options.RootPassword);
        Assert.Equal("sd3", options.DatabaseName);
    }

    [Fact]
    public void AddDatabaseSeeder_WithConfigure_ShouldOverrideDefaults()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDatabaseSeeder(opt =>
        {
            opt.ContainerName = "custom-container";
            opt.HostPort = 9999;
        });

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<DatabaseSeedOptions>();

        Assert.Equal("custom-container", options.ContainerName);
        Assert.Equal(9999, options.HostPort);

        Assert.Equal("sd5", options.RootPassword);
    }

    [Fact]
    public void AddDatabaseSeeder_ShouldResolve_IDatabaseSeeder()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDatabaseSeeder();

        var provider = services.BuildServiceProvider();

        var seeder = provider.GetService<IDatabaseSeeder>();
        Assert.NotNull(seeder);
        Assert.IsType<DatabaseSeeder>(seeder);
    }

    [Fact]
    public async Task RunDatabaseSeederAsync_ShouldCallEnsureAsync()
    {
        var mockSeeder = new Mock<IDatabaseSeeder>();
        mockSeeder.Setup(s => s.EnsureAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(mockSeeder.Object);
        services.AddSingleton(new DatabaseSeedOptions());

        var provider = services.BuildServiceProvider();

        await provider.RunDatabaseSeederAsync();

        mockSeeder.Verify(s => s.EnsureAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RunDatabaseSeederAsync_WhenSeederThrows_ShouldRethrow()
    {
        var mockSeeder = new Mock<IDatabaseSeeder>();
        mockSeeder.Setup(s => s.EnsureAsync(It.IsAny<CancellationToken>()))
                  .ThrowsAsync(new InvalidOperationException("seed failed"));

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(mockSeeder.Object);
        services.AddSingleton(new DatabaseSeedOptions());

        var provider = services.BuildServiceProvider();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => provider.RunDatabaseSeederAsync());
    }

    [Fact]
    public void AddDatabaseSeeder_CalledTwice_ShouldNotThrow()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        var act = () =>
        {
            services.AddDatabaseSeeder();
            services.AddDatabaseSeeder();
        };

        var exception = Record.Exception(act);
        Assert.Null(exception);
    }
}
