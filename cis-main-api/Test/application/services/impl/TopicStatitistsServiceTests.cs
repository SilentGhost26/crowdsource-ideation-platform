using API.Application.Dto.Topics;
using API.Application.services.Impl;
using API.Domain.Entities;
using API.Domain.Repository;
using Moq;

namespace Test.application.services.impl;

public class TopicStatisticsServiceTests
{
    private readonly Mock<ITopicRepository> _topicRepositoryMock;
    private readonly TopicStatisticsService _topicStatisticsService;

    public TopicStatisticsServiceTests()
    {
        _topicRepositoryMock = new Mock<ITopicRepository>();
        _topicStatisticsService = new TopicStatisticsService(_topicRepositoryMock.Object);
    }

    [Fact]
    public async Task GetTopStatistics_WithDefaultLimit_ReturnsTenTopics()
    {
        var topics = GenerateTopics(10);
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(topics);

        var result = await _topicStatisticsService.GetTopStatistics(cancellationToken: CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(10, result.Count);
    }

    [Fact]
    public async Task GetTopStatistics_WithCustomLimit_ReturnsCorrectCount()
    {
        var topics = GenerateTopics(5);
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(topics);

        var result = await _topicStatisticsService.GetTopStatistics(limit: 5, cancellationToken: CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
    }

    [Fact]
    public async Task GetTopStatistics_ReturnsTopicsOrderedByIdeasDescending()
    {
        var topics = new List<Topic>
        {
            CreateTopicWithIdeas("Topic B", 10),
            CreateTopicWithIdeas("Topic C", 5),
            CreateTopicWithIdeas("Topic A", 1),
        };
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(topics);

        var result = await _topicStatisticsService.GetTopStatistics(limit: 3, cancellationToken: CancellationToken.None);

        Assert.Equal("Topic B", result[0].Title);
        Assert.Equal("Topic C", result[1].Title);
        Assert.Equal("Topic A", result[2].Title);
    }

    [Fact]
    public async Task GetTopStatistics_WhenLimitExceedsAvailableTopics_ReturnsAllTopics()
    {
        var topics = GenerateTopics(3);
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(topics);

        var result = await _topicStatisticsService.GetTopStatistics(limit: 10, cancellationToken: CancellationToken.None);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetTopStatistics_WhenNoTopicsExist_ReturnsEmptyList()
    {
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Topic>());

        var result = await _topicStatisticsService.GetTopStatistics(cancellationToken: CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetTopStatistics_ReturnsMappedDtoFieldsCorrectly()
    {
        var expectedUserId = Guid.NewGuid().ToString();
        var topic = new Topic
        {
            Id = Guid.NewGuid().ToString(),
            Title = "Mapped Topic",
            Description = "Mapped Description",
            UserId = expectedUserId,
            Status = "ACTIVE",
            Ideas = new List<Idea>()
        };
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Topic> { topic });

        var result = await _topicStatisticsService.GetTopStatistics(limit: 1, cancellationToken: CancellationToken.None);

        Assert.Single(result);
        var dto = result[0];
        Assert.Equal(topic.Id, dto.Id);
        Assert.Equal("Mapped Topic", dto.Title);
        Assert.Equal("Mapped Description", dto.Description);
        Assert.Equal(expectedUserId, dto.UserId);
        Assert.Equal("ACTIVE", dto.Status);
    }

    [Fact]
    public async Task GetTopStatistics_ReturnsListOfTopicResponseDto()
    {
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(GenerateTopics(3));

        var result = await _topicStatisticsService.GetTopStatistics(cancellationToken: CancellationToken.None);

        Assert.IsType<List<TopicResponseDto>>(result);
    }

    [Fact]
    public async Task GetTopStatistics_WhenRepositoryThrows_ExceptionIsNotSwallowed()
    {
        _topicRepositoryMock
            .Setup(r => r.GetTopTopics(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Database is unavailable"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _topicStatisticsService.GetTopStatistics(cancellationToken: CancellationToken.None));
    }

    // --- Helpers ---

    private static List<Topic> GenerateTopics(int count)
    {
        var topics = new List<Topic>();
        for (int i = 0; i < count; i++)
            topics.Add(CreateTopicWithIdeas($"Topic {i + 1}", i));
        return topics;
    }

    private static Topic CreateTopicWithIdeas(string title, int ideaCount)
    {
        var ideas = Enumerable.Range(0, ideaCount)
            .Select(_ => new Idea { Id = Guid.NewGuid().ToString() })
            .ToList();

        return new Topic
        {
            Id = Guid.NewGuid().ToString(),
            Title = title,
            Description = $"Description for {title}",
            UserId = Guid.NewGuid().ToString(),
            Status = "ACTIVE",
            Ideas = ideas
        };
    }
}