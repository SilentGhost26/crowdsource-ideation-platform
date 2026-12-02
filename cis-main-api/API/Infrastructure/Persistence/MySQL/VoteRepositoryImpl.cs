using System;
using API.Domain.Entities;
using API.Domain.Repository;
using API.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence.MySQL;

public class VoteRepositoryImpl(CisDbContext context) : IVoteRepository
{
    public async Task<Vote> CreateVote(Vote vote, CancellationToken cancellationToken = default)
    {
        context.Votes.Add(vote);
        await context.SaveChangesAsync(cancellationToken);
        return vote;
    }

    public async Task DeleteVote(Vote vote, CancellationToken cancellationToken = default)
    {
        context.Votes.Remove(vote);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Vote>? GetVoteByUserIdIdeaId(string userId, string ideaId, CancellationToken cancellationToken = default)
    {
        return await context.Votes.FirstOrDefaultAsync(v => v.UserId == userId && v.IdeaId == ideaId);
    }
}
