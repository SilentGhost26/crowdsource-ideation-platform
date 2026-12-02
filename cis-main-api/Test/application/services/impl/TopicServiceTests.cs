using API.Application.Dto.Topics;
using API.Application.services;
using API.Application.services.Impl;
using API.Domain.Entities;
using API.Domain.Repository;
using Moq;
using Xunit;

namespace Test.application.services.impl;

public class TopicServiceTests
{
    private readonly Mock<ITopicRepository> _topicRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly TopicService _topicService;

    public TopicServiceTests()
    {
        _topicRepositoryMock = new Mock<ITopicRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        _topicService = new TopicService(_topicRepositoryMock.Object, _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task CreateTopicAsync_WhenUserNotAuthenticated_ThrowsUnauthorized()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns(string.Empty);
 
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _topicService.CreateTopicAsync(new TopicCreateRequestDto { Title = "T", PublishImmediately = false }));
    }
 
    [Fact]
    public async Task CreateTopicAsync_WhenPublishImmediately_SetsStatusActive()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock
            .Setup(r => r.CreateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Topic t, CancellationToken _) => t);
 
        var result = await _topicService.CreateTopicAsync(new TopicCreateRequestDto { Title = "T", PublishImmediately = true });
 
        Assert.Equal("ACTIVE", result.Status);
    }
 
    [Fact]
    public async Task CreateTopicAsync_WhenNotPublishImmediately_SetsStatusDraft()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock
            .Setup(r => r.CreateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Topic t, CancellationToken _) => t);
 
        var result = await _topicService.CreateTopicAsync(new TopicCreateRequestDto { Title = "T", PublishImmediately = false });
 
        Assert.Equal("DRAFT", result.Status);
    }
 
    [Fact]
    public async Task CreateTopicAsync_MapsFieldsCorrectly()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock
            .Setup(r => r.CreateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Topic t, CancellationToken _) => t);
 
        var request = new TopicCreateRequestDto { Title = "My Topic", Description = "Desc", PublishImmediately = false };
        var result = await _topicService.CreateTopicAsync(request);
 
        Assert.Equal("My Topic", result.Title);
        Assert.Equal("Desc", result.Description);
        Assert.Equal("user-1", result.UserId);
    }
 
    // GET BY ID
 
    [Fact]
    public async Task GetTopicByIdAsync_WhenExists_ReturnsDto()
    {
        var topic = BuildTopic("topic-1", "ACTIVE");
        _topicRepositoryMock.Setup(r => r.GetById("topic-1", It.IsAny<CancellationToken>())).ReturnsAsync(topic);
 
        var result = await _topicService.GetTopicByIdAsync("topic-1");
 
        Assert.NotNull(result);
        Assert.Equal("topic-1", result.Id);
    }
 
    [Fact]
    public async Task GetTopicByIdAsync_WhenNotFound_ThrowsKeyNotFoundException()
    {
        _topicRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
 
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _topicService.GetTopicByIdAsync("non-existent"));
    }
 
    // GET PAGINATED
 
    [Fact]
    public async Task GetTopicsPaginatedAsync_ReturnsPaginatedDto()
    {
        var topics = new List<Topic> { BuildTopic("t1", "ACTIVE"), BuildTopic("t2", "DRAFT") };
        _topicRepositoryMock.Setup(r => r.GetTopicsPaginated(1, 10, null, "desc", It.IsAny<CancellationToken>())).ReturnsAsync(topics);
        _topicRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(2);
 
        var result = await _topicService.GetTopicsPaginatedAsync(1, 10, null, "desc");
 
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
    }
 
    [Fact]
    public async Task GetTopicsPaginatedAsync_MapsItemsCorrectly()
    {
        var topics = new List<Topic> { BuildTopic("t1", "ACTIVE") };
        _topicRepositoryMock.Setup(r => r.GetTopicsPaginated(1, 5, "ACTIVE", "asc", It.IsAny<CancellationToken>())).ReturnsAsync(topics);
        _topicRepositoryMock.Setup(r => r.Count(It.IsAny<CancellationToken>())).ReturnsAsync(1);
 
        var result = await _topicService.GetTopicsPaginatedAsync(1, 5, "ACTIVE", "asc");
 
        Assert.IsType<TopicResponseDto>(result.Items[0]);
        Assert.Equal("t1", result.Items[0].Id);
    }
 
    [Fact]
    public async Task GetCompleteTopicListAsync_ReturnsAllTopics()
    {
        var topics = new List<Topic> { BuildTopic("t1", "ACTIVE"), BuildTopic("t2", "DRAFT") };
        _topicRepositoryMock.Setup(r => r.GetAllTopics(It.IsAny<CancellationToken>())).ReturnsAsync(topics);
 
        var result = await _topicService.GetCompleteTopicListAsync();
 
        Assert.Equal(2, result.Count);
    }
 
    [Fact]
    public async Task GetCompleteTopicListAsync_WhenEmpty_ReturnsEmptyList()
    {
        _topicRepositoryMock.Setup(r => r.GetAllTopics(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Topic>());
 
        var result = await _topicService.GetCompleteTopicListAsync();
 
        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateTopicAsync_WhenTopicNotFound_ThrowsKeyNotFoundException()
    {
        _topicRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
 
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _topicService.UpdateTopicAsync("non-existent", new TopicUpdateRequestDto { Title = "X" }));
    }
 
    [Fact]
    public async Task UpdateTopicAsync_WhenStatusIsInvalid_ThrowsArgumentException()
    {
        var topic = BuildTopic("t1", "DRAFT");
        _topicRepositoryMock.Setup(r => r.GetById("t1", It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _currentUserServiceMock.Setup(s => s.UserId).Returns(topic.UserId);
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(false);
 
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _topicService.UpdateTopicAsync("t1", new TopicUpdateRequestDto { Status = "INVALID" }));
    }
 
    [Fact]
    public async Task UpdateTopicAsync_WhenChangingActiveToDraft_ThrowsInvalidOperation()
    {
        var topic = BuildTopic("t1", "ACTIVE");
        _topicRepositoryMock.Setup(r => r.GetById("t1", It.IsAny<CancellationToken>())).ReturnsAsync(topic);
        _currentUserServiceMock.Setup(s => s.UserId).Returns(topic.UserId);
        _currentUserServiceMock.Setup(s => s.IsAdmin).Returns(false);
 
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _topicService.UpdateTopicAsync("t1", new TopicUpdateRequestDto { Status = "DRAFT" }));
    }

    [Fact]
    public async Task DeleteTopicAsync_WhenTopicNotFound_ThrowsKeyNotFoundException()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-1");
        _topicRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Topic?)null);
 
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _topicService.DeleteTopicAsync("non-existent"));
    }
 
    private static Topic BuildTopic(string id, string status) => new()
    {
        Id = id,
        Title = $"Topic {id}",
        Description = "Desc",
        UserId = "owner-1",
        Status = status,
        IsSoftDeleted = false
    };

    [Fact]
    public async Task UpdateTopicAsync_WhenTopicExistsAndUserIsOwner_UpdatesAndReturnsDto()
    {
        var topicId = Guid.NewGuid().ToString();
        var userId = "owner-id";
        var existingTopic = new Topic { Id = topicId, UserId = userId, Title = "Old Title", Status = "DRAFT", IsSoftDeleted = false };
        var updatedTopic = new Topic { Id = topicId, UserId = userId, Title = "New Title", Status = "ACTIVE", IsSoftDeleted = false };

        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(existingTopic);
        _topicRepositoryMock.Setup(r => r.UdateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>())).ReturnsAsync(updatedTopic);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.IsAdmin).Returns(false);

        var request = new TopicUpdateRequestDto { Title = "New Title", Status = "ACTIVE" };

        var result = await _topicService.UpdateTopicAsync(topicId, request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("New Title", result.Title);
        _topicRepositoryMock.Verify(r => r.UdateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task UpdateTopicAsync_WhenUserIsNotOwnerButIsAdmin_UpdatesAndReturnsDto()
    {
        var topicId = Guid.NewGuid().ToString();
        var existingTopic = new Topic { Id = topicId, UserId = "owner-id", Title = "Old Title", Status = "DRAFT", IsSoftDeleted = false };
        var updatedTopic = new Topic { Id = topicId, UserId = "owner-id", Title = "Admin Edit", Status = "ACTIVE", IsSoftDeleted = false };

        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(existingTopic);
        _topicRepositoryMock.Setup(r => r.UdateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>())).ReturnsAsync(updatedTopic);
        _currentUserServiceMock.Setup(c => c.UserId).Returns("admin-id");
        _currentUserServiceMock.Setup(c => c.IsAdmin).Returns(true);

        var request = new TopicUpdateRequestDto { Title = "Admin Edit", Status = "ACTIVE" };

        var result = await _topicService.UpdateTopicAsync(topicId, request, CancellationToken.None);

        Assert.Equal("Admin Edit", result.Title);
        _topicRepositoryMock.Verify(r => r.UdateTopic(It.IsAny<Topic>(), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task UpdateTopicAsync_WhenUserIsNotOwnerAndNotAdmin_ThrowsUnauthorized()
    {
        var topicId = Guid.NewGuid().ToString();
        var existingTopic = new Topic { Id = topicId, UserId = "owner-id", IsSoftDeleted = false };

        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(existingTopic);
        _currentUserServiceMock.Setup(c => c.UserId).Returns("intruder-id");
        _currentUserServiceMock.Setup(c => c.IsAdmin).Returns(false);

        var request = new TopicUpdateRequestDto { Title = "Hacked Title" };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _topicService.UpdateTopicAsync(topicId, request, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteTopicAsync_WhenUserIsOwner_CallsRepositoryDelete()
    {
        var topicId = Guid.NewGuid().ToString();
        var userId = "owner-id";
        var existingTopic = new Topic { Id = topicId, UserId = userId, IsSoftDeleted = false };

        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(existingTopic);
        _topicRepositoryMock.Setup(r => r.DeleteTopicById(topicId, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _currentUserServiceMock.Setup(c => c.IsAdmin).Returns(false);

        await _topicService.DeleteTopicAsync(topicId, CancellationToken.None);

        _topicRepositoryMock.Verify(r => r.DeleteTopicById(topicId, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task DeleteTopicAsync_WhenUserIsNotOwnerButIsAdmin_CallsRepositoryDelete()
    {
        var topicId = Guid.NewGuid().ToString();
        var existingTopic = new Topic { Id = topicId, UserId = "owner-id", IsSoftDeleted = false };

        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(existingTopic);
        _topicRepositoryMock.Setup(r => r.DeleteTopicById(topicId, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _currentUserServiceMock.Setup(c => c.UserId).Returns("admin-id");
        _currentUserServiceMock.Setup(c => c.IsAdmin).Returns(true);

        await _topicService.DeleteTopicAsync(topicId, CancellationToken.None);

        _topicRepositoryMock.Verify(r => r.DeleteTopicById(topicId, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task DeleteTopicAsync_WhenUserIsNotOwnerAndNotAdmin_ThrowsUnauthorized()
    {
        var topicId = Guid.NewGuid().ToString();
        var existingTopic = new Topic { Id = topicId, UserId = "owner-id", IsSoftDeleted = false };

        _topicRepositoryMock.Setup(r => r.GetById(topicId, It.IsAny<CancellationToken>())).ReturnsAsync(existingTopic);
        _currentUserServiceMock.Setup(c => c.UserId).Returns("intruder-id");
        _currentUserServiceMock.Setup(c => c.IsAdmin).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _topicService.DeleteTopicAsync(topicId, CancellationToken.None));
    }
}