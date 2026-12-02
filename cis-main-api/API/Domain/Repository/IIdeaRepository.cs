using System;
using API.Domain.Entities;

namespace API.Domain.Repository;

public interface IIdeaRepository
{
    Task<Idea> CreateIdea(Idea idea, CancellationToken cancellationToken = default);
    Task<IEnumerable<Idea>> GetAllIdeas(CancellationToken cancellationToken = default);
    Task<IEnumerable<Idea>> GetIdeasPaginated(int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default);
    Task<Idea> GetById(string ideaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Idea>> GetIdeasByTopicId(string topicId, int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default);
    Task<Idea> UpdateIdea(Idea idea, CancellationToken cancellationToken = default);
    Task DeleteIdea(string ideaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Idea>> GetTopIdeas(string? topicId, int limit = 10, CancellationToken cancellationToken = default);
    Task<int> Count(CancellationToken cancellationToken = default);
    Task<int> CountVotesByIdea(string ideaId, CancellationToken cancellationToken = default);
}
