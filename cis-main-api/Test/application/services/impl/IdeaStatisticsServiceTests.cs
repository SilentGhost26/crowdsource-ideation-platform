using API.Application.Dto.Ideas;
using API.Application.services.Impl;
using API.Domain.Entities;
using API.Domain.Repository;
using Moq;
using Xunit;

namespace Test.application.services;

public class IdeaStatisticsServiceTests
{
    private readonly Mock<IIdeaRepository> _ideaRepositoryMock;
    private readonly Mock<ITopicRepository> _topicRepositoryMock;
    private readonly IdeaStatisticsService _ideaStatisticsService;

    public IdeaStatisticsServiceTests()
    {
        _ideaRepositoryMock = new Mock<IIdeaRepository>();
        _topicRepositoryMock = new Mock<ITopicRepository>();

        _ideaStatisticsService = new IdeaStatisticsService(_ideaRepositoryMock.Object, _topicRepositoryMock.Object);
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIdIsNull_ReturnsAllIdeasWithDefaultLimit()
    {
        var ideas = GenerateIdeas(null, 10);
        _topicRepositoryMock.Setup(r => r.GetById(null, It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(null, 10, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(null, 10, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(10, result.Count);
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIdIsNull_ExposesUserIdOnAllIdeas()
    {
        var ideas = GenerateIdeas(null, 3);
        _topicRepositoryMock.Setup(r => r.GetById(null, It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(null, 10, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(null, 10, CancellationToken.None);

        Assert.All(result, dto => Assert.NotNull(dto.UserId));
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIdIsNull_ReturnsIdeasOrderedByVotesDescending()
    {
        // El repositorio devuelve ya ordenado; simulamos ese orden
        var ideas = new List<Idea>
        {
            CreateIdeaWithVotes("Idea B", null, 20),
            CreateIdeaWithVotes("Idea C", null, 8),
            CreateIdeaWithVotes("Idea A", null, 1),
        };
        _topicRepositoryMock.Setup(r => r.GetById(null, It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(null, 3, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(null, 3, CancellationToken.None);

        Assert.Equal("Idea B", result[0].Title);
        Assert.Equal("Idea C", result[1].Title);
        Assert.Equal("Idea A", result[2].Title);
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIdProvidedButNotFound_ReturnsEmptyList()
    {
        var topicId = Guid.NewGuid().ToString();
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 10, It.IsAny<CancellationToken>())).ReturnsAsync((List<Idea>?)null);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 10, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIsNotAnonymous_ExposesUserId()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        var ideas = GenerateIdeas(topicId, 3);
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 10, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 10, CancellationToken.None);

        Assert.All(result, dto => Assert.NotNull(dto.UserId));
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIsNotAnonymous_ReturnsOnlyIdeasBelongingToTopic()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        var topicIdeas = GenerateIdeas(topicId, 3);
        // El repositorio ya filtra por topicId; simulamos que devuelve solo los correctos
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 10, It.IsAny<CancellationToken>())).ReturnsAsync(topicIdeas);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 10, CancellationToken.None);

        Assert.Equal(3, result.Count);
        Assert.All(result, dto => Assert.Equal(topicId, dto.TopicId));
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIsNotAnonymous_ReturnsIdeasOrderedByVotesDescending()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        var ideas = new List<Idea>
        {
            CreateIdeaWithVotes("High", topicId, 15),
            CreateIdeaWithVotes("Mid",  topicId, 7),
            CreateIdeaWithVotes("Low",  topicId, 2),
        };
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 3, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 3, CancellationToken.None);

        Assert.Equal("High", result[0].Title);
        Assert.Equal("Mid",  result[1].Title);
        Assert.Equal("Low",  result[2].Title);
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIsAnonymous_HidesUserIdOnAllIdeas()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, true);
        var ideas = GenerateIdeas(topicId, 3);
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 10, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 10, CancellationToken.None);

        Assert.All(result, dto => Assert.Null(dto.UserId));
    }

    [Fact]
    public async Task GetTopIdeas_WhenTopicIsAnonymous_StillReturnsOtherFields()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, true);
        var ideas = new List<Idea> { CreateIdeaWithVotes("Anon Idea", topicId, 3) };
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 1, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.CountVotesByIdea(ideas[0].Id, It.IsAny<CancellationToken>())).ReturnsAsync(ideas[0].Votes.Count);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 1, CancellationToken.None);

        Assert.Single(result);
        var dto = result[0];
        Assert.Null(dto.UserId);
        Assert.NotNull(dto.Id);
        Assert.Equal(topicId, dto.TopicId);
        Assert.Equal("Anon Idea", dto.Title);
        Assert.Equal(3, dto.VotesCount);
    }

    [Fact]
    public async Task GetTopIdeas_WithCustomLimit_ReturnsCorrectCount()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        var ideas = GenerateIdeas(topicId, 4);
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 4, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 4, CancellationToken.None);

        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task GetTopIdeas_WhenNoIdeasExist_ReturnsEmptyList()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 10, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Idea>());

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 10, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetTopIdeas_MapsVotesCountCorrectly()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        var ideas = new List<Idea> { CreateIdeaWithVotes("Vote Test", topicId, 7) };
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 1, It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.CountVotesByIdea(ideas[0].Id, It.IsAny<CancellationToken>())).ReturnsAsync(ideas[0].Votes.Count);

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 1, CancellationToken.None);

        Assert.Equal(7, result[0].VotesCount);
    }

    [Fact]
    public async Task GetTopIdeas_ReturnsListOfStatIdeaResponseDto()
    {
        var topicId = Guid.NewGuid().ToString();
        var topic = CreateTopic(topicId, false);
        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _ideaRepositoryMock.Setup(r => r.GetTopIdeas(topicId, 10, It.IsAny<CancellationToken>())).ReturnsAsync(GenerateIdeas(topicId, 2));

        var result = await _ideaStatisticsService.GetTopIdeas(topicId, 10, CancellationToken.None);

        Assert.IsType<List<StatIdeaResponseDto>>(result);
    }

    // --- Helpers ---

    private static Topic CreateTopic(string topicId, bool isAnonymous) => new()
    {
        Id = topicId,
        Title = "Test Topic",
        Description = "Test Description",
        UserId = Guid.NewGuid().ToString(),
        Status = "ACTIVE",
        IsAnonymous = isAnonymous,
        Ideas = new List<Idea>()
    };

    private static List<Idea> GenerateIdeas(string? topicId, int count)
    {
        var ideas = new List<Idea>();
        for (int i = 0; i < count; i++)
            ideas.Add(CreateIdeaWithVotes($"Idea {i + 1}", topicId, voteCount: i + 1));
        return ideas;
    }

    private static Idea CreateIdeaWithVotes(string title, string? topicId, int voteCount)
    {
        var votes = Enumerable.Range(0, voteCount)
                              .Select(_ => new Vote { Id = Guid.NewGuid().ToString() })
                              .ToList();
        return new Idea
        {
            Id = Guid.NewGuid().ToString(),
            Title = title,
            Description = $"Description for {title}",
            TopicId = topicId ?? Guid.NewGuid().ToString(),
            UserId = Guid.NewGuid().ToString(),
            Votes = votes
        };
    }
}