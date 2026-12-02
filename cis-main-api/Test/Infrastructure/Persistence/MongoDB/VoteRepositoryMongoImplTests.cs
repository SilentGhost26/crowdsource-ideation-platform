using API.Domain.Entities;
using API.Infrastructure.Persistence.MongoDB;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Moq;
using Xunit;
using FluentAssertions;

namespace Test.Infrastructure.Persistence.MongoDB;

public class VoteRepositoryMongoImplTests
{
    private readonly Mock<IMongoClient> _mongoClientMock;
    private readonly Mock<IMongoDatabase> _mongoDatabaseMock;
    private readonly Mock<IMongoCollection<Idea>> _ideaCollectionMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly VoteRepositoryMongoImpl _repository;

    public VoteRepositoryMongoImplTests()
    {
        _mongoClientMock = new Mock<IMongoClient>();
        _mongoDatabaseMock = new Mock<IMongoDatabase>();
        _ideaCollectionMock = new Mock<IMongoCollection<Idea>>();
        var configMock = new Mock<IConfiguration>();

        configMock.Setup(c => c["MongoSettings:DatabaseName"]).Returns("sd3");

        _mongoClientMock.Setup(c => c.GetDatabase(It.IsAny<string>(), null)).Returns(_mongoDatabaseMock.Object);
        _mongoDatabaseMock.Setup(d => d.GetCollection<Idea>("ideas", null)).Returns(_ideaCollectionMock.Object);

        _repository = new VoteRepositoryMongoImpl(_mongoClientMock.Object, configMock.Object);
    }

    [Fact]
    public async Task CreateVote_PushesVoteIntoIdeaArray_AndReturnsVote()
    {
        var vote = new Vote { IdeaId = "idea-123", UserId = "user-1", Status = "UPVOTE" };

        var result = await _repository.CreateVote(vote);

        result.Should().NotBeNull();
        result.IdeaId.Should().Be("idea-123");

        _ideaCollectionMock.Verify(c => c.UpdateOneAsync(
            It.IsAny<FilterDefinition<Idea>>(),
            It.IsAny<UpdateDefinition<Idea>>(),
            null,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteVote_PullsVoteFromIdeaArray()
    {
        var voteToDelete = new Vote { IdeaId = "idea-123", UserId = "user-1" };

        await _repository.DeleteVote(voteToDelete);

        _ideaCollectionMock.Verify(c => c.UpdateOneAsync(
            It.IsAny<FilterDefinition<Idea>>(),
            It.IsAny<UpdateDefinition<Idea>>(),
            null,
            It.IsAny<CancellationToken>()), Times.Once);
    }
}