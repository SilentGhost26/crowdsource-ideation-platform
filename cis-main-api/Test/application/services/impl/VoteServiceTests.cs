using API.Application.Dto.Votes;
using API.Application.services;
using API.Application.services.Impl;
using API.Domain.Entities;
using API.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Test.application.services.impl;

public class VoteServiceTests
{
    private readonly Mock<IVoteRepository> _voteRepositoryMock;
    private readonly Mock<IIdeaRepository> _ideaRepositoryMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly VoteService _voteService;

    public VoteServiceTests()
    {
        _voteRepositoryMock = new Mock<IVoteRepository>();
        _ideaRepositoryMock = new Mock<IIdeaRepository>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();

        _voteService = new VoteService(_voteRepositoryMock.Object, _ideaRepositoryMock.Object, _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task SubmitVoteAsync_WithValidData_ReturnsVoteResponseDto_HappyPath()
    {
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid().ToString();
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _ideaRepositoryMock.Setup(r => r.GetById(ideaId, It.IsAny<CancellationToken>())).ReturnsAsync(new Idea { Id = ideaId, IsSoftDeleted = false });
        _voteRepositoryMock
    .Setup(r => r.CreateVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()))
    .ReturnsAsync((Vote vote, CancellationToken _) => vote);

        var result = await _voteService.SubmitVoteAsync(ideaId, new SubmitVoteRequestDto { Status = "LIKE" }, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(ideaId, result.IdeaId);
        Assert.Equal(userId, result.UserId);
        Assert.Equal("LIKE", result.Status);
        Assert.False(string.IsNullOrEmpty(result.Id));
        _voteRepositoryMock.Verify(r => r.CreateVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task SubmitVoteAsync_WhenUserIsNotAuthenticated_ThrowsUnauthorizedAccessException()
    {
        _currentUserServiceMock.Setup(c => c.UserId).Returns((string?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _voteService.SubmitVoteAsync(Guid.NewGuid().ToString(), new SubmitVoteRequestDto { Status = "LIKE" }, CancellationToken.None));

        _voteRepositoryMock.Verify(r => r.CreateVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task SubmitVoteAsync_WhenIdeaNotFound_ThrowsKeyNotFoundException()
    {
        var userId = Guid.NewGuid().ToString();
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _ideaRepositoryMock.Setup(r => r.GetById(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Idea?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _voteService.SubmitVoteAsync(Guid.NewGuid().ToString(), new SubmitVoteRequestDto { Status = "LIKE" }, CancellationToken.None));

        _voteRepositoryMock.Verify(r => r.CreateVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task SubmitVoteAsync_WhenStatusIsInvalid_ThrowsArgumentException()
    {
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid().ToString();
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _ideaRepositoryMock.Setup(r => r.GetById(ideaId, It.IsAny<CancellationToken>())).ReturnsAsync(new Idea { Id = ideaId, IsSoftDeleted = false });

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _voteService.SubmitVoteAsync(ideaId, new SubmitVoteRequestDto { Status = "NEUTRAL" }, CancellationToken.None));

        Assert.Contains("LIKE", ex.Message);
        Assert.Contains("DISLIKE", ex.Message);
        _voteRepositoryMock.Verify(r => r.CreateVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task SubmitVoteAsync_WhenVoteAlreadyExists_ThrowsInvalidOperationException()
    {
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid().ToString();
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _ideaRepositoryMock.Setup(r => r.GetById(ideaId, It.IsAny<CancellationToken>())).ReturnsAsync(new Idea { Id = ideaId, IsSoftDeleted = false });
        _voteRepositoryMock
            .Setup(r => r.CreateVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DbUpdateException("Duplicate entry — unique_vote constraint violated"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _voteService.SubmitVoteAsync(ideaId, new SubmitVoteRequestDto { Status = "LIKE" }, CancellationToken.None));
    }

    [Fact]
    public async Task RemoveVoteAsync_WhenVoteExists_RemovesVote_HappyPath()
    {
        var userId = Guid.NewGuid().ToString();
        var ideaId = Guid.NewGuid().ToString();
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);

        var existingVote = new Vote { Id = Guid.NewGuid().ToString(), IdeaId = ideaId, UserId = userId, Status = "LIKE" };
        _voteRepositoryMock.Setup(r => r.GetVoteByUserIdIdeaId(userId, ideaId, It.IsAny<CancellationToken>())).ReturnsAsync(existingVote);
        _voteRepositoryMock.Setup(r => r.DeleteVote(existingVote, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _voteService.RemoveVoteAsync(ideaId, CancellationToken.None);

        _voteRepositoryMock.Verify(r => r.DeleteVote(existingVote, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task RemoveVoteAsync_WhenVoteNotFound_ThrowsKeyNotFoundException()
    {
        var userId = Guid.NewGuid().ToString();
        _currentUserServiceMock.Setup(c => c.UserId).Returns(userId);
        _voteRepositoryMock.Setup(r => r.GetVoteByUserIdIdeaId(userId, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Vote?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _voteService.RemoveVoteAsync(Guid.NewGuid().ToString(), CancellationToken.None));

        _voteRepositoryMock.Verify(r => r.DeleteVote(It.IsAny<Vote>(), It.IsAny<CancellationToken>()), Times.Never());
    }
}