using API.Infrastructure.Seed;
using Xunit;

namespace Test.Infrastructure.Seed;

public sealed class DatabaseSeedOptionsTests
{
    [Fact]
    public void SectionName_ShouldBe_DatabaseSeed()
    {
        Assert.Equal("DatabaseSeed", DatabaseSeedOptions.SectionName);
    }

    [Fact]
    public void DefaultContainerName_ShouldBe_Sd3Db()
    {
        var options = new DatabaseSeedOptions();
        Assert.Equal("sd3db", options.ContainerName);
    }

    [Fact]
    public void DefaultHostPort_ShouldBe_3307()
    {
        var options = new DatabaseSeedOptions();
        Assert.Equal(3307, options.HostPort);
    }

    [Fact]
    public void DefaultRootPassword_ShouldBe_Sd5()
    {
        var options = new DatabaseSeedOptions();
        Assert.Equal("sd5", options.RootPassword);
    }

    [Fact]
    public void DefaultDatabaseName_ShouldBe_Sd3()
    {
        var options = new DatabaseSeedOptions();
        Assert.Equal("sd3", options.DatabaseName);
    }

    [Fact]
    public void DefaultContainerStartDelayMs_ShouldBePositive()
    {
        var options = new DatabaseSeedOptions();
        Assert.True(options.ContainerStartDelayMs > 0);
    }

    [Fact]
    public void DefaultConnectionRetries_ShouldBePositive()
    {
        var options = new DatabaseSeedOptions();
        Assert.True(options.ConnectionRetries > 0);
    }

    [Fact]
    public void DefaultRetryDelayMs_ShouldBePositive()
    {
        var options = new DatabaseSeedOptions();
        Assert.True(options.RetryDelayMs > 0);
    }

    [Fact]
    public void Options_CanBeCustomized_ViaInitSyntax()
    {
        // init-only setters allow override without subclassing
        var custom = new DatabaseSeedOptions
        {
            ContainerName = "test-container",
            HostPort = 13307,
            RootPassword = "secret",
            DatabaseName = "testdb",
            ContainerStartDelayMs = 1,
            ConnectionRetries = 2,
            RetryDelayMs = 100
        };

        Assert.Equal("test-container", custom.ContainerName);
        Assert.Equal(13307, custom.HostPort);
        Assert.Equal("secret", custom.RootPassword);
        Assert.Equal("testdb", custom.DatabaseName);
        Assert.Equal(1, custom.ContainerStartDelayMs);
        Assert.Equal(2, custom.ConnectionRetries);
        Assert.Equal(100, custom.RetryDelayMs);
    }
}
