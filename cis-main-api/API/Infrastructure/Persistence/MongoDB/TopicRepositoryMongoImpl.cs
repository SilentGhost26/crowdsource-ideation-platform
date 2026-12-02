using API.Domain.Entities;
using API.Domain.Repository;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System.Configuration;

namespace API.Infrastructure.Persistence.MongoDB;

public class TopicRepositoryMongoImpl : ITopicRepository
{
    private readonly IMongoCollection<Topic> _topics;
    private readonly IConfiguration _configuration;

    public TopicRepositoryMongoImpl(IMongoClient client, IConfiguration configuration)
    {
        _configuration = configuration;
        var dbName = _configuration["MongoSettings:DatabaseName"];
        var database = client.GetDatabase(dbName);
        _topics = database.GetCollection<Topic>("topics");
    }

    public async Task<int> Count(CancellationToken cancellationToken)
    {
        return (int)await _topics.CountDocumentsAsync(t => true, cancellationToken: cancellationToken);
    }

    public async Task<Topic> CreateTopic(Topic topic, CancellationToken cancellationToken = default)
    {
        await _topics.InsertOneAsync(topic, cancellationToken: cancellationToken);
        return topic;
    }

    public async Task DeleteTopicById(string topicId, CancellationToken cancellationToken)
    {
        var update = Builders<Topic>.Update
            .Set(t => t.IsSoftDeleted, true)
            .Set(t => t.DeletedAt, DateTime.UtcNow);

        await _topics.UpdateOneAsync(t => t.Id == topicId, update, cancellationToken: cancellationToken);
    }

    public async Task<IEnumerable<Topic>> GetAllTopics(CancellationToken cancellationToken = default)
    {
        return await _topics.Find(t => !t.IsSoftDeleted)
            .SortByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Topic> GetById(string topicId, CancellationToken cancellationToken = default)
    {
        return await _topics.Find(t => t.Id == topicId && !t.IsSoftDeleted)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<Topic>> GetTopicsPaginated(int pageNumber, int pageSize, string? status, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var query = _topics.AsQueryable().Where(t => !t.IsSoftDeleted);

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
        if (dbTopic == null) return topic;

        dbTopic.Title = topic.Title ?? dbTopic.Title;
        dbTopic.Description = topic.Description ?? dbTopic.Description;
        dbTopic.Status = topic.Status ?? dbTopic.Status;
        dbTopic.UpdatedAt = DateTime.UtcNow;

        await _topics.ReplaceOneAsync(t => t.Id == topic.Id, dbTopic, cancellationToken: cancellationToken);
        return dbTopic;
    }

    public async Task<IEnumerable<Topic>> GetTopTopics(int limit = 10, CancellationToken cancellationToken = default)
    {
        var pipeline = new[]
        {
        new BsonDocument("$match", new BsonDocument("isSoftDeleted", false)),
        new BsonDocument("$lookup", new BsonDocument
        {
            { "from", "ideas" },
            { "localField", "_id" },
            { "foreignField", "topicId" },
            { "as", "ideasData" }
        }),
        new BsonDocument("$addFields", new BsonDocument("ideasCount", new BsonDocument("$size", "$ideasData"))),
        new BsonDocument("$sort", new BsonDocument("ideasCount", -1)),
        new BsonDocument("$limit", limit),
        new BsonDocument("$project", new BsonDocument
        {
            { "ideasData", 0 },
            { "ideasCount", 0 }
        })
    };

        var results = await _topics.Aggregate<BsonDocument>(pipeline, cancellationToken: cancellationToken)
                                   .ToListAsync(cancellationToken);

        return results.Select(doc => BsonSerializer.Deserialize<Topic>(doc));
    }
}