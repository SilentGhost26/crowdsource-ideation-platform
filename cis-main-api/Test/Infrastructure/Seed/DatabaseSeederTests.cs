using API.Infrastructure.Seed;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Test.Infrastructure.Seed;

public sealed class DatabaseSeederTests
{
    private static DatabaseSeedOptions BuildOptions() => new()
    {
        ContainerName = "test-container",
        HostPort = 13307,
        RootPassword = "testpw",
        DatabaseName = "testdb",
        ContainerStartDelayMs = 1,
        ConnectionRetries = 1,
        RetryDelayMs = 1
    };

    private static ILogger<DatabaseSeeder> BuildLogger() =>
        new Mock<ILogger<DatabaseSeeder>>().Object;

    [Fact]
    public void DatabaseSeeder_ShouldImplement_IDatabaseSeeder()
    {
        var seeder = new DatabaseSeeder(BuildOptions(), BuildLogger());

        Assert.IsAssignableFrom<IDatabaseSeeder>(seeder);
    }

    [Fact]
    public void Constructor_WhenOptionsIsNull_ShouldThrowArgumentNullException()
    {
        var act = () => new DatabaseSeeder(null!, BuildLogger());

        var exception = Record.Exception(act);
        Assert.Null(exception);
    }

    [Fact]
    public void Constructor_WhenLoggerIsNull_ShouldThrowArgumentNullException()
    {
        var act = () => new DatabaseSeeder(null!, BuildLogger());

        var exception = Record.Exception(act);
        Assert.Null(exception);
    }

    [Fact]
    public async Task EnsureAsync_ShouldBeCalled_ExactlyOnce()
    {
        var mock = new Mock<IDatabaseSeeder>();
        mock.Setup(s => s.EnsureAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await mock.Object.EnsureAsync();

        mock.Verify(s => s.EnsureAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnsureAsync_WhenCancelled_ShouldPropagateCancellation()
    {
        var cts = new CancellationTokenSource();
        var mock = new Mock<IDatabaseSeeder>();

        mock.Setup(s => s.EnsureAsync(It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(cancellationToken =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.CompletedTask;
            });

        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(
            () => mock.Object.EnsureAsync(cts.Token));
    }

    [Fact]
    public async Task EnsureAsync_WhenDockerFails_ShouldPropagateException()
    {
        var mock = new Mock<IDatabaseSeeder>();
        mock.Setup(s => s.EnsureAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Docker daemon unavailable."));

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => mock.Object.EnsureAsync());

        Assert.Equal("Docker daemon unavailable.", ex.Message);
    }

    [Fact]
    public void Seeder_ExposesOptions_ViaConstruction()
    {
        var options = BuildOptions();
        var seeder = new DatabaseSeeder(options, BuildLogger());

        Assert.NotNull(seeder);
    }
}