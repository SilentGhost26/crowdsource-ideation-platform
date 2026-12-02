using System;
using API.Domain.Entities;

namespace API.Domain.Repository;

public interface IVoteRepository
{
    Task<Vote> CreateVote(Vote vote, CancellationToken cancellationToken = default);
    Task DeleteVote(Vote vote, CancellationToken cancellationToken = default);
    Task<Vote>? GetVoteByUserIdIdeaId(string userId, string ideaId, CancellationToken cancellationToken = default);   
}
