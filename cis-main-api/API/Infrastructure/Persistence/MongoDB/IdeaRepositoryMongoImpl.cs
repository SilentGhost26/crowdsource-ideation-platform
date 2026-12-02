using API.Domain.Entities;
using API.Domain.Repository;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace API.Infrastructure.Persistence.MongoDB;

public class IdeaRepositoryMongoImpl : IIdeaRepository
{
    private readonly IMongoCollection<Idea> _ideas;
    private readonly IMongoCollection<Topic> _topics;

    public IdeaRepositoryMongoImpl(IMongoClient client, IConfiguration configuration)
    {
        var dbName = configuration["MongoSettings:DatabaseName"];
        var database = client.GetDatabase(dbName);
        _ideas = database.GetCollection<Idea>("ideas");
        _topics = database.GetCollection<Topic>("topics");
    }

    public async Task<int> Count(CancellationToken cancellationToken = default)
    {
        return (int)await _ideas.CountDocumentsAsync(i => true, cancellationToken: cancellationToken);
    }

    public async Task<int> CountVotesByIdea(string ideaId, CancellationToken cancellationToken = default)
    {
        var idea = await _ideas.Find(i => i.Id == ideaId).FirstOrDefaultAsync(cancellationToken);
        return idea?.Votes?.Count ?? 0;
    }

    public async Task<Idea> CreateIdea(Idea idea, CancellationToken cancellationToken = default)
    {
        await _ideas.InsertOneAsync(idea, cancellationToken: cancellationToken);
        return idea;
    }

    public async Task DeleteIdea(string ideaId, CancellationToken cancellationToken = default)
    {
        var update = Builders<Idea>.Update
            .Set(i => i.IsSoftDeleted, true)
            .Set(i => i.DeletedAt, DateTime.UtcNow);

        await _ideas.UpdateOneAsync(i => i.Id == ideaId, update, cancellationToken: cancellationToken);
    }

    public async Task<IEnumerable<Idea>> GetAllIdeas(CancellationToken cancellationToken = default)
    {
        return await _ideas.Find(i => !i.IsSoftDeleted)
            .SortByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Idea> GetById(string ideaId, CancellationToken cancellationToken = default)
    {
        return await _ideas.Find(i => i.Id == ideaId && !i.IsSoftDeleted)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Idea>> GetIdeasByTopicId(string topicId, int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var query = _ideas.AsQueryable().Where(i => i.TopicId == topicId && !i.IsSoftDeleted);

        if (!string.IsNullOrWhiteSpace(sortByCreatedAt) && sortByCreatedAt.ToLower() == "asc")
            query = query.OrderBy(i => i.CreatedAt);
        else
            query = query.OrderByDescending(i => i.CreatedAt);

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Idea>> GetIdeasPaginated(int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var query = _ideas.AsQueryable().Where(i => !i.IsSoftDeleted);

        if (!string.IsNullOrWhiteSpace(sortByCreatedAt) && sortByCreatedAt.ToLower() == "asc")
            query = query.OrderBy(i => i.CreatedAt);
        else
            query = query.OrderByDescending(i => i.CreatedAt);

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Idea>> GetTopIdeas(string? topicId, int limit = 10, CancellationToken cancellationToken = default)
    {
        var query = _ideas.AsQueryable().Where(i => !i.IsSoftDeleted);
        if (topicId != null) query = query.Where(i => i.TopicId == topicId);

        return await query
            .OrderByDescending(i => (i.Votes ?? new List<Vote>()).Count)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<Idea> UpdateIdea(Idea idea, CancellationToken cancellationToken = default)
    {
        var dbIdea = await GetById(idea.Id, cancellationToken);
        if (dbIdea == null) return idea;

        dbIdea.Title = idea.Title;
        dbIdea.Description = idea.Description;
        dbIdea.UpdatedAt = DateTime.UtcNow;

        await _ideas.ReplaceOneAsync(i => i.Id == idea.Id, dbIdea, cancellationToken: cancellationToken);
        return dbIdea;
    }
}