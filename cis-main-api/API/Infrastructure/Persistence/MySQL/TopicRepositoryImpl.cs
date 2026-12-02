using System;
using API.Domain.Entities;
using API.Domain.Repository;
using API.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence.MySQL;

public class TopicRepositoryImpl(CisDbContext context) : ITopicRepository
{
    public async Task<int> Count(CancellationToken cancellationToken)
    {
        return await context.Topics.CountAsync(cancellationToken);
    }

    public async Task<Topic> CreateTopic(Topic topic, CancellationToken cancellationToken = default)
    {
        context.Topics.Add(topic);
        await context.SaveChangesAsync(cancellationToken);
        return topic;
    }

    public async Task DeleteTopicById(string topicId, CancellationToken cancellationToken)
    {
        var topic = await GetById(topicId, cancellationToken);
        topic.IsSoftDeleted = true;
        topic.DeletedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

    }

    public async Task<IEnumerable<Topic>> GetAllTopics(CancellationToken cancellationToken = default)
    {
        var items = await context.Topics
            .Where(t => !t.IsSoftDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
        return items.ToList();
    }

    public async Task<Topic> GetById(string topicId, CancellationToken cancellationToken = default)
    {
        var topic = await context.Topics.FirstOrDefaultAsync(t => t.Id == topicId && !t.IsSoftDeleted, cancellationToken);
        return topic;
    }

    public async Task<IEnumerable<Topic>> GetTopicsPaginated(int pageNumber, int pageSize, string? status, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var query = context.Topics.Where(t => !t.IsSoftDeleted).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status.ToUpper() == status.ToUpper());

        if (!string.IsNullOrWhiteSpace(sortByCreatedAt) && sortByCreatedAt.ToLower() == "asc")
            query = query.OrderBy(t => t.CreatedAt);
        else
            query = query.OrderByDescending(t => t.CreatedAt);

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<Topic> UdateTopic(Topic topic, CancellationToken cancellationToken = default)
    {
        var dbTopic = await GetById(topic.Id, cancellationToken);

        dbTopic.Title = topic.Title ?? topic.Title;
        dbTopic.Description = topic.Description ?? topic.Description;
        dbTopic.Status = topic.Status ?? dbTopic.Status;
        dbTopic.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
        return dbTopic;
    }

    public async Task<IEnumerable<Topic>> GetTopTopics(int limit = 10, CancellationToken cancellationToken = default)
    {
        return await context.Topics
        .OrderByDescending(i => i.Ideas.Count())
        .Take(limit)
        .ToListAsync(cancellationToken);
    }
}
