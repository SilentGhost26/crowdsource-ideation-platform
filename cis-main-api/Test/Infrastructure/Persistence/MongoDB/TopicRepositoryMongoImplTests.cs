using API.Domain.Entities;
using API.Infrastructure.Persistence.MongoDB;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Moq;

namespace Test.Infrastructure.Persistence.MongoDB;

public class TopicRepositoryMongoImplTests
{
    private readonly Mock<IMongoClient> _mongoClientMock;
    private readonly Mock<IMongoDatabase> _mongoDatabaseMock;
    private readonly Mock<IMongoCollection<Topic>> _topicCollectionMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly TopicRepositoryMongoImpl _repository;

    public TopicRepositoryMongoImplTests()
    {
        _mongoClientMock = new Mock<IMongoClient>();
        _mongoDatabaseMock = new Mock<IMongoDatabase>();
        _topicCollectionMock = new Mock<IMongoCollection<Topic>>();
        _configurationMock = new Mock<IConfiguration>();

        _configurationMock.Setup(c => c["MongoSettings:DatabaseName"]).Returns("sd3");
        _mongoClientMock.Setup(c => c.GetDatabase(It.IsAny<string>(), null)).Returns(_mongoDatabaseMock.Object);
        _mongoDatabaseMock.Setup(d => d.GetCollection<Topic>("topics", null)).Returns(_topicCollectionMock.Object);

        _repository = new TopicRepositoryMongoImpl(_mongoClientMock.Object, _configurationMock.Object);
    }

    [Fact]
    public async Task CreateTopic_ShouldInsertTopic_AndReturnIt()
    {
        var newTopic = new Topic { Id = "topic_123", Title = "Test Topic", Description = "Test" };

        var result = await _repository.CreateTopic(newTopic);

        result.Should().NotBeNull();
        _topicCollectionMock.Verify(c => c.InsertOneAsync(It.IsAny<Topic>(), It.IsAny<InsertOneOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteTopicById_ShouldUpdateIsSoftDeletedToTrue()
    {
        var topicId = "topic_123";

        await _repository.DeleteTopicById(topicId, CancellationToken.None);

        _topicCollectionMock.Verify(c => c.UpdateOneAsync(
            It.IsAny<FilterDefinition<Topic>>(),
            It.IsAny<UpdateDefinition<Topic>>(),
            null,
            It.IsAny<CancellationToken>()), Times.Once);
    }
}