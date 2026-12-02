using System;
using API.Domain.Entities;
using API.Domain.Repository;
using API.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence.MySQL;

public class IdeaRepositoryImpl(CisDbContext context) : IIdeaRepository
{
    public async Task<int> Count(CancellationToken cancellationToken = default)
    {
        return await context.Ideas.CountAsync(cancellationToken);
    }

    public async Task<int> CountVotesByIdea(string ideaId, CancellationToken cancellationToken = default)
    {
        var n = await context.Votes.Where(v => v.IdeaId == ideaId).CountAsync(cancellationToken);
        return await context.Votes.Where(v => v.IdeaId == ideaId).CountAsync(cancellationToken);
    }

    public async Task<Idea> CreateIdea(Idea idea, CancellationToken cancellationToken = default)
    {
        context.Ideas.Add(idea);
        await context.SaveChangesAsync(cancellationToken);
        return idea;
    }

    public async Task DeleteIdea(string ideaId, CancellationToken cancellationToken = default)
    {
        var idea = await GetById(ideaId, cancellationToken);
        idea.IsSoftDeleted = true;
        idea.DeletedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Idea>> GetAllIdeas(CancellationToken cancellationToken = default)
    {
        var items = await context.Ideas
            .Where(i => !i.IsSoftDeleted)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
        return items;
    }

    public async Task<Idea> GetById(string ideaId, CancellationToken cancellationToken = default)
    {
        return await context.Ideas.FirstOrDefaultAsync(i => i.Id == ideaId && !i.IsSoftDeleted, cancellationToken);
    }

    public async Task<IEnumerable<Idea>> GetIdeasByTopicId(string topicId, int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var query = context.Ideas.Where(i => i.TopicId == topicId && !i.IsSoftDeleted).AsQueryable();
        if (!string.IsNullOrWhiteSpace(sortByCreatedAt) && sortByCreatedAt.ToLower() == "asc")
            query = query.OrderBy(i => i.CreatedAt);
        else
            query = query.OrderByDescending(i => i.CreatedAt);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return query;
    }

    public async Task<IEnumerable<Idea>> GetIdeasPaginated(int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var query = context.Ideas.Where(i => !i.IsSoftDeleted).AsQueryable();
        if (!string.IsNullOrWhiteSpace(sortByCreatedAt) && sortByCreatedAt.ToLower() == "asc")
            query = query.OrderBy(i => i.CreatedAt);
        else
            query = query.OrderByDescending(i => i.CreatedAt);
        
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return items;
    }

    public async Task<IEnumerable<Idea>> GetTopIdeas(string? topicId, int limit = 10, CancellationToken cancellationToken = default)
    {
        var topic = topicId != null
            ? await context.Topics.FirstOrDefaultAsync(j => j.Id == topicId, cancellationToken)
            : null;

            if (topicId != null && topic == null)
            {
                return [];
            }

        var response = await context.Ideas
        .Where(i => topicId == null || i.TopicId == topicId)
        .OrderByDescending(i => i.Votes.Count())
        .Take(limit)
        .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<Idea> UpdateIdea(Idea idea, CancellationToken cancellationToken = default)
    {
        var dbIdea = await GetById(idea.Id, cancellationToken);
        dbIdea.Title = idea.Title;
        dbIdea.Description = idea.Description;
        dbIdea.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
        return dbIdea;
    }
}
