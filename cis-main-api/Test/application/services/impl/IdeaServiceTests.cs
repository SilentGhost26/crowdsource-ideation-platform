using API.Application.Dto.Ideas;
using API.Application.Dto.Shared;
using API.Application.Exceptions;
using API.Application.services;
using API.Application.services.Impl;
using API.Domain.Entities;
using API.Domain.Repository;
using Moq;
using Xunit;

namespace Test.application.services.impl;

public class IdeaServiceTests
{
    private readonly Mock<IIdeaRepository> _ideaRepositoryMock;
    private readonly Mock<ITopicRepository> _topicRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly IdeaService _sut;

    public IdeaServiceTests()
    {
        _ideaRepositoryMock = new Mock<IIdeaRepository>();
        _topicRepositoryMock = new Mock<ITopicRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        _sut = new IdeaService(_ideaRepositoryMock.Object, _topicRepositoryMock.Object, _currentUserServiceMock.Object);
    }

    // CREATE

    [Fact]
    public async Task CreateIdeaAsync_UserNotAuthenticated_Throws()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns(string.Empty);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _sut.CreateIdeaAsync("topic-1", BuildValidRequest()));
    }

    [Fact]
    public async Task CreateIdeaAsync_TopicNotFound_Throws()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);

        await Assert.ThrowsAsync<TopicNotFoundException>(() =>
            _sut.CreateIdeaAsync("topic-1", BuildValidRequest()));
    }

    [Theory]
    [InlineData("DRAFT")]
    [InlineData("INACTIVE")]
    [InlineData("ARCHIVED")]
    public async Task CreateIdeaAsync_TopicNotActive_Throws(string status)
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", status));

        await Assert.ThrowsAsync<TopicNotActiveException>(() =>
            _sut.CreateIdeaAsync("topic-1", BuildValidRequest()));
    }

    [Fact]
    public async Task CreateIdeaAsync_Valid_CreatesIdea()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));

        var request = BuildValidRequest();
        _ideaRepositoryMock
            .Setup(r => r.CreateIdea(It.IsAny<Idea>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Idea idea, CancellationToken _) => idea);

        var result = await _sut.CreateIdeaAsync("topic-1", request);

        Assert.NotNull(result);
        Assert.Equal("topic-1", result.TopicId);
        Assert.Equal("user-1", result.UserId);
        Assert.Equal(request.Title, result.Title);
    }

    [Fact]
    public async Task CreateIdeaAsync_Anonymous_SetsUserIdNull()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock
            .Setup(r => r.CreateIdea(It.IsAny<Idea>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Idea idea, CancellationToken _) => idea);

        var result = await _sut.CreateIdeaAsync("topic-1", BuildValidRequest(isAnonymous: true));

        Assert.Null(result.UserId);
    }

    // READ

    [Fact]
    public async Task GetIdeaByIdAsync_Exists_ReturnsIdea()
    {
        var idea = BuildIdea("idea-1", "topic-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);

        var result = await _sut.GetIdeaByIdAsync("idea-1");

        Assert.NotNull(result);
        Assert.Equal("idea-1", result.Id);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_TopicNotFound_Throws()
    {
        _topicRepositoryMock.Setup(r => r.GetById("non-existent-topic", It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);

        await Assert.ThrowsAsync<TopicNotFoundException>(() =>
            _sut.GetIdeasByTopicAsync("non-existent-topic", 1, 10, "desc"));
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_TopicExistsNoIdeas_ReturnsEmptyPaginated()
    {
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock.Setup(r => r.GetIdeasByTopicId("topic-1", 1, 10, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(new List<Idea>());
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(0);

        var result = await _sut.GetIdeasByTopicAsync("topic-1", 1, 10, "desc");

        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_ExcludesSoftDeletedIdeas()
    {
        var ideas = new List<Idea> { BuildIdea("idea-2", "topic-1") };
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock.Setup(r => r.GetIdeasByTopicId("topic-1", 1, 10, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.GetIdeasByTopicAsync("topic-1", 1, 10, "desc");

        Assert.Single(result.Items);
        Assert.Equal("idea-2", result.Items[0].Id);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_OnlyReturnsIdeasOfGivenTopic()
    {
        var ideas = new List<Idea> { BuildIdea("idea-1", "topic-1") };
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock.Setup(r => r.GetIdeasByTopicId("topic-1", 1, 10, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.GetIdeasByTopicAsync("topic-1", 1, 10, "desc");

        Assert.Single(result.Items);
        Assert.Equal("idea-1", result.Items[0].Id);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_SortDesc_ReturnsNewestFirst()
    {
        var ideas = new List<Idea>
        {
            BuildIdea("idea-new", "topic-1", createdAt: DateTime.UtcNow),
            BuildIdea("idea-old", "topic-1", createdAt: DateTime.UtcNow.AddDays(-2)),
        };
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock.Setup(r => r.GetIdeasByTopicId("topic-1", 1, 10, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var result = await _sut.GetIdeasByTopicAsync("topic-1", 1, 10, "desc");

        Assert.Equal("idea-new", result.Items[0].Id);
        Assert.Equal("idea-old", result.Items[1].Id);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_SortAsc_ReturnsOldestFirst()
    {
        var ideas = new List<Idea>
        {
            BuildIdea("idea-old", "topic-1", createdAt: DateTime.UtcNow.AddDays(-2)),
            BuildIdea("idea-new", "topic-1", createdAt: DateTime.UtcNow),
        };
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock.Setup(r => r.GetIdeasByTopicId("topic-1", 1, 10, "asc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var result = await _sut.GetIdeasByTopicAsync("topic-1", 1, 10, "asc");

        Assert.Equal("idea-old", result.Items[0].Id);
        Assert.Equal("idea-new", result.Items[1].Id);
    }

    [Fact]
    public async Task GetIdeasByTopicAsync_Pagination_ReturnsCorrectPage()
    {
        var ideas = new List<Idea>
        {
            BuildIdea("idea-3", "topic-1"),
            BuildIdea("idea-2", "topic-1"),
        };
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(BuildTopic("topic-1", "ACTIVE"));
        _ideaRepositoryMock.Setup(r => r.GetIdeasByTopicId("topic-1", 2, 2, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var result = await _sut.GetIdeasByTopicAsync("topic-1", 2, 2, "desc");

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.PageNumber);
    }

    // UPDATE

    [Fact]
    public async Task UpdateIdeaAsync_UserIsOwner_Updates()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(false);

        var idea = BuildIdea("idea-1", "topic-1", userId: "user-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);
        _ideaRepositoryMock
            .Setup(r => r.UpdateIdea(It.IsAny<Idea>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(idea); // ← Task<Idea>, no Task

        var result = await _sut.UpdateIdeaAsync("idea-1", new UpdateIdeaRequest { Title = "New" });

        Assert.Equal("New", result.Title);
    }

    [Fact]
    public async Task UpdateIdeaAsync_UserIsNotOwnerButIsAdmin_Updates()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("admin-user");
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(true);

        var idea = BuildIdea("idea-1", "topic-1", userId: "user-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);
        _ideaRepositoryMock
            .Setup(r => r.UpdateIdea(It.IsAny<Idea>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(idea); // ← Task<Idea>, no Task

        var result = await _sut.UpdateIdeaAsync("idea-1", new UpdateIdeaRequest { Title = "Admin Update" });

        Assert.Equal("Admin Update", result.Title);
    }

    [Fact]
    public async Task UpdateIdeaAsync_NotOwnerAndNotAdmin_Throws()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-2");
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(false);

        var idea = BuildIdea("idea-1", "topic-1", userId: "user-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _sut.UpdateIdeaAsync("idea-1", new UpdateIdeaRequest()));
    }

    // DELETE

    [Fact]
    public async Task DeleteIdeaAsync_UserIsOwner_CallsRepositoryDelete()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(false);

        var idea = BuildIdea("idea-1", "topic-1", userId: "user-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);
        _ideaRepositoryMock.Setup(r => r.DeleteIdea("idea-1", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _sut.DeleteIdeaAsync("idea-1");

        _ideaRepositoryMock.Verify(r => r.DeleteIdea("idea-1", It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task DeleteIdeaAsync_UserIsNotOwnerButIsAdmin_CallsRepositoryDelete()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("admin-user");
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(true);

        var idea = BuildIdea("idea-1", "topic-1", userId: "user-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);
        _ideaRepositoryMock.Setup(r => r.DeleteIdea("idea-1", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _sut.DeleteIdeaAsync("idea-1");

        _ideaRepositoryMock.Verify(r => r.DeleteIdea("idea-1", It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task DeleteIdeaAsync_NotOwnerAndNotAdmin_Throws()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-2");
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(false);

        var idea = BuildIdea("idea-1", "topic-1", userId: "user-1");
        _ideaRepositoryMock.Setup(r => r.GetById("idea-1", It.IsAny<CancellationToken>())).ReturnsAsync(idea);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _sut.DeleteIdeaAsync("idea-1"));
    }

    [Fact]
    public async Task GetAllIdeasAsync_ReturnsPaginatedDto()
    {
        var ideas = new List<Idea> { BuildIdea("i1", "123", userId: "user-1"), BuildIdea("i2", "123", userId: "user-1") };
        _ideaRepositoryMock.Setup(r => r.GetIdeasPaginated(1, 10, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(2);
 
        var result = await _sut.GetAllIdeasAsync(1, 10, "desc");
 
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
    }
 
    [Fact]
    public async Task GetAllIdeasAsync_WhenEmpty_ReturnsEmptyPaginated()
    {
        _ideaRepositoryMock.Setup(r => r.GetIdeasPaginated(1, 10, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(new List<Idea>());
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(0);
 
        var result = await _sut.GetAllIdeasAsync(1, 10, "desc");
 
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }
 
    [Fact]
    public async Task GetAllIdeasAsync_MapsItemsToDto()
    {
        var ideas = new List<Idea> { BuildIdea("i1", "123", userId: "user-1") };
        _ideaRepositoryMock.Setup(r => r.GetIdeasPaginated(1, 5, "asc", It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
        _ideaRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(1);
 
        var result = await _sut.GetAllIdeasAsync(1, 5, "asc");
 
        Assert.IsType<IdeaResponseDto>(result.Items[0]);
        Assert.Equal("i1", result.Items[0].Id);
    }
 
    // GET COMPLETE LIST
 
    [Fact]
    public async Task GetCompleteIdeaListAsync_ReturnsAllIdeas()
    {
        var ideas = new List<Idea> { 
        BuildIdea("i1", "123", userId: "user-1"), 
        BuildIdea("i2", "123", userId: "user-1"), 
        BuildIdea("i3", "123", userId: "user-1") };
        _ideaRepositoryMock.Setup(r => r.GetAllIdeas(It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
 
        var result = await _sut.GetCompleteIdeaListAsync();
 
        Assert.Equal(3, result.Count);
    }
 
    [Fact]
    public async Task GetCompleteIdeaListAsync_WhenEmpty_ReturnsEmptyList()
    {
        _ideaRepositoryMock.Setup(r => r.GetAllIdeas(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Idea>());
 
        var result = await _sut.GetCompleteIdeaListAsync();
 
        Assert.Empty(result);
    }
 
    [Fact]
    public async Task GetCompleteIdeaListAsync_MapsItemsToDto()
    {
        var ideas = new List<Idea> { BuildIdea("i1", "123", userId: "user-1") };
        _ideaRepositoryMock.Setup(r => r.GetAllIdeas(It.IsAny<CancellationToken>())).ReturnsAsync(ideas);
 
        var result = await _sut.GetCompleteIdeaListAsync();
 
        Assert.IsType<IdeaResponseDto>(result[0]);
        Assert.Equal("i1", result[0].Id);
    }
 
    // GET BY ID — not found
 
    [Fact]
    public async Task GetIdeaByIdAsync_WhenNotFound_ThrowsKeyNotFoundException()
    {
        _ideaRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Idea?)null);
 
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.GetIdeaByIdAsync("non-existent"));
    }
 
    // UPDATE — not found
 
    [Fact]
    public async Task UpdateIdeaAsync_WhenIdeaNotFound_ThrowsKeyNotFoundException()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _ideaRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Idea?)null);
 
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.UpdateIdeaAsync("non-existent", new UpdateIdeaRequest { Title = "X" }));
    }
 
    // DELETE — not found
 
    [Fact]
    public async Task DeleteIdeaAsync_WhenIdeaNotFound_ThrowsKeyNotFoundException()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _ideaRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Idea?)null);
 
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.DeleteIdeaAsync("non-existent"));
    }
 
    // ANONYMOUS mapping
 
    [Fact]
    public async Task GetCompleteIdeaListAsync_AnonymousIdea_HidesUserId()
    {
        var idea = new Idea
    {
        Id = "i1", TopicId = "topic-1", Title = "Idea i1",
        UserId = "user-1",
        IsAnonymous = true,
        IsSoftDeleted = false,
        CreatedAt = DateTime.UtcNow
    };
    _ideaRepositoryMock
        .Setup(r => r.GetAllIdeas(It.IsAny<CancellationToken>()))
        .ReturnsAsync(new List<Idea> { idea });

    var result = await _sut.GetCompleteIdeaListAsync();

    Assert.Null(result[0].UserId);
    }
 

    private static IdeaCreateRequestDto BuildValidRequest(bool isAnonymous = false) => new()
    {
        Title = "Test Idea",
        Description = "Test Description",
        IsAnonymous = isAnonymous
    };

    private static Topic BuildTopic(string id, string status) => new()
    {
        Id = id,
        Title = "Test Topic",
        UserId = "owner",
        Status = status,
        CreatedAt = DateTime.UtcNow
    };

    private static Idea BuildIdea(
        string id,
        string topicId,
        bool softDeleted = false,
        DateTime? createdAt = null,
        string? userId = null) => new()
    {
        Id = id,
        TopicId = topicId,
        Title = $"Idea {id}",
        UserId = userId,
        IsSoftDeleted = softDeleted,
        CreatedAt = createdAt ?? DateTime.UtcNow
    };
}