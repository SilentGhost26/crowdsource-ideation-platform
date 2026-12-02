using API.Domain.Entities;
using API.Domain.Repository;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace API.Infrastructure.Persistence.MongoDB;

public class VoteRepositoryMongoImpl : IVoteRepository
{
    private readonly IMongoCollection<Idea> _ideas;

    public VoteRepositoryMongoImpl(IMongoClient client, IConfiguration configuration)
    {
        var dbName = configuration["MongoSettings:DatabaseName"];
        var database = client.GetDatabase(dbName);
        _ideas = database.GetCollection<Idea>("ideas");
    }

    public async Task<Vote> CreateVote(Vote vote, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Idea>.Filter.Eq(i => i.Id, vote.IdeaId);
        var update = Builders<Idea>.Update.Push(i => i.Votes, vote);

        await _ideas.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return vote;
    }

    public async Task DeleteVote(Vote vote, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Idea>.Filter.Eq(i => i.Id, vote.IdeaId);
        var update = Builders<Idea>.Update.PullFilter(i => i.Votes, v => v.UserId == vote.UserId);

        await _ideas.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
    }

    public async Task<Vote>? GetVoteByUserIdIdeaId(string userId, string ideaId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Idea>.Filter.Eq(i => i.Id, ideaId);
        var idea = await _ideas.Find(filter).FirstOrDefaultAsync(cancellationToken);

        if (idea == null || idea.Votes == null)
            return null!;

        return idea.Votes.FirstOrDefault(v => v.UserId == userId);
    }
}