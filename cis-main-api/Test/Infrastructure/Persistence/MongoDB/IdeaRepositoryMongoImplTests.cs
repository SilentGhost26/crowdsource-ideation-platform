using API.Domain.Entities;
using API.Infrastructure.Persistence.MongoDB;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Moq;
using Xunit;

namespace Test.Infrastructure.Persistence.MongoDB;

public class IdeaRepositoryMongoImplTests
{
    private readonly Mock<IMongoClient> _mockClient;
    private readonly Mock<IMongoDatabase> _mockDatabase;
    private readonly Mock<IMongoCollection<Idea>> _mockIdeaCollection;
    private readonly Mock<IMongoCollection<Topic>> _mockTopicCollection;
    private readonly Mock<IConfiguration> _mockConfig;
    private readonly IdeaRepositoryMongoImpl _repository;

    public IdeaRepositoryMongoImplTests()
    {
        _mockClient = new Mock<IMongoClient>();
        _mockDatabase = new Mock<IMongoDatabase>();
        _mockIdeaCollection = new Mock<IMongoCollection<Idea>>();
        _mockTopicCollection = new Mock<IMongoCollection<Topic>>();
        _mockConfig = new Mock<IConfiguration>();

        _mockConfig.Setup(c => c["MongoSettings:DatabaseName"]).Returns("sd3");

        _mockClient.Setup(c => c.GetDatabase(It.IsAny<string>(), null)).Returns(_mockDatabase.Object);
        _mockDatabase.Setup(d => d.GetCollection<Idea>("ideas", null)).Returns(_mockIdeaCollection.Object);
        _mockDatabase.Setup(d => d.GetCollection<Topic>("topics", null)).Returns(_mockTopicCollection.Object);

        _repository = new IdeaRepositoryMongoImpl(_mockClient.Object, _mockConfig.Object);
    }

    [Fact]
    public async Task CreateIdea_ShouldInsertIdea_AndReturnIt()
    {
        var newIdea = new Idea { Id = "idea_123", Title = "Test Title", Description = "Test Desc" };

        var result = await _repository.CreateIdea(newIdea);

        result.Should().NotBeNull();
        _mockIdeaCollection.Verify(c => c.InsertOneAsync(It.IsAny<Idea>(), null, It.IsAny<CancellationToken>()), Times.Once);
    }
}