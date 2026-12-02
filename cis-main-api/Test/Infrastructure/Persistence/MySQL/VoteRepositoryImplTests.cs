using API.Domain.Entities;
using API.Infrastructure.DbContext;
using API.Infrastructure.Persistence.MySQL;
using Microsoft.EntityFrameworkCore;
using Xunit;
 
namespace Test.Infrastructure.Persistence.MySQL;

public class VoteRepositoryImplTests
{
private static CisDbContext BuildContext() =>
        new(new DbContextOptionsBuilder<CisDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
 
    [Fact]
    public async Task CreateVote_SavesAndReturnsVote()
    {
        var context = BuildContext();
        var voteRepository = new VoteRepositoryImpl(context);
        var vote = new Vote { Id = "v1", IdeaId = "i1", UserId = "u1", Status = "LIKE" };
 
        var result = await voteRepository.CreateVote(vote);
 
        Assert.NotNull(result);
        Assert.Equal("v1", result.Id);
        Assert.Equal(1, await context.Votes.CountAsync());
    }
 
    [Fact]
    public async Task GetVoteByUserIdIdeaId_WhenExists_ReturnsVote()
    {
        var context = BuildContext();
        context.Votes.Add(new Vote { Id = "v1", IdeaId = "i1", UserId = "u1", Status = "LIKE" });
        await context.SaveChangesAsync();
        var voteRepository = new VoteRepositoryImpl(context);
 
        var result = await voteRepository.GetVoteByUserIdIdeaId("u1", "i1");
 
        Assert.NotNull(result);
        Assert.Equal("v1", result!.Id);
    }
 
    [Fact]
    public async Task GetVoteByUserIdIdeaId_WhenNotFound_ReturnsNull()
    {
        var context = BuildContext();
        var voteRepository = new VoteRepositoryImpl(context);
 
        var result = await voteRepository.GetVoteByUserIdIdeaId("u1", "i1");
 
        Assert.Null(result);
    }
 
    [Fact]
    public async Task DeleteVote_RemovesVote()
    {
        var context = BuildContext();
        var vote = new Vote { Id = "v1", IdeaId = "i1", UserId = "u1", Status = "LIKE" };
        context.Votes.Add(vote);
        await context.SaveChangesAsync();
        var voteRepository = new VoteRepositoryImpl(context);
 
        await voteRepository.DeleteVote(vote);
 
        Assert.Equal(0, await context.Votes.CountAsync());
    }
}
