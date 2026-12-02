using API.Application.Dto.Votes;
using API.Domain.Entities;
using API.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace API.Application.services.Impl;

public class VoteService(IVoteRepository voteRepository, IIdeaRepository ideaRepository, ICurrentUserService currentUserService) : IVoteService
{
    public async Task<VoteResponseDto> SubmitVoteAsync(string ideaId, SubmitVoteRequestDto request, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId)) throw new UnauthorizedAccessException("User is not authenticated.");

        var idea = await ideaRepository.GetById(ideaId);
        if (idea == null) throw new KeyNotFoundException($"Idea with ID {ideaId} does not exist.");

        var status = request.Status?.ToUpper();
        if (status != "LIKE" && status != "DISLIKE")
            throw new ArgumentException("Invalid vote status. Allowed values are 'LIKE' or 'DISLIKE'.");

        var vote = new Vote
        {
            Id = Guid.NewGuid().ToString(),
            IdeaId = ideaId,
            UserId = userId,
            Status = status
        };

        try
        {
            await voteRepository.CreateVote(vote, cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException("The user has already voted on this idea.");
        }

        return MapToDto(vote);
    }

    public async Task RemoveVoteAsync(string ideaId, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId)) throw new UnauthorizedAccessException("User is not authenticated.");

        Vote? vote = await voteRepository.GetVoteByUserIdIdeaId(userId, ideaId, cancellationToken);
        if (vote == null) throw new KeyNotFoundException("Vote not found for this idea and user.");

        await voteRepository.DeleteVote(vote, cancellationToken);
    }

    private static VoteResponseDto MapToDto(Vote vote) => new()
    {
        Id = vote.Id,
        IdeaId = vote.IdeaId,
        UserId = vote.UserId,
        Status = vote.Status
    };
}
