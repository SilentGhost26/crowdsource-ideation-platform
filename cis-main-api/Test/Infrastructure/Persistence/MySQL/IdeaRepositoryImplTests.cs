using API.Domain.Entities;
using API.Infrastructure.DbContext;
using API.Infrastructure.Persistence.MySQL;
using Microsoft.EntityFrameworkCore;
using Xunit;
 
namespace Test.Infrastructure.Persistence.MySQL;
 
public class IdeaRepositoryImplTests
{
    private static CisDbContext BuildContext() =>
        new(new DbContextOptionsBuilder<CisDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
 
    private static Idea BuildIdea(string id, string topicId, bool softDeleted = false) => new()
    {
        Id = id,
        TopicId = topicId,
        Title = $"Idea {id}",
        Description = "Default test description",
        IsSoftDeleted = softDeleted,
        CreatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task CreateIdea_SavesAndReturnsIdea()
    {
        var context = BuildContext();
        var ideaRepository = new IdeaRepositoryImpl(context);
        var idea = BuildIdea("i1", "t1");
 
        var result = await ideaRepository.CreateIdea(idea);
 
        Assert.NotNull(result);
        Assert.Equal("i1", result.Id);
        Assert.Equal(1, await context.Ideas.CountAsync());
    }
 
    [Fact]
    public async Task GetById_WhenExists_ReturnsIdea()
    {
        var ctx = BuildContext();
        ctx.Ideas.Add(BuildIdea("i1", "t1"));
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var result = await ideaRepository.GetById("i1");
 
        Assert.NotNull(result);
        Assert.Equal("i1", result.Id);
    }
 
    [Fact]
    public async Task GetById_WhenSoftDeleted_ReturnsNull()
    {
        var ctx = BuildContext();
        ctx.Ideas.Add(BuildIdea("i1", "t1", softDeleted: true));
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var result = await ideaRepository.GetById("i1");
 
        Assert.Null(result);
    }
 
    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNull()
    {
        var ctx = BuildContext();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var result = await ideaRepository.GetById("non-existent");
 
        Assert.Null(result);
    }
 
    [Fact]
    public async Task DeleteIdea_SetsSoftDeletedAndDeletedAt()
    {
        var ctx = BuildContext();
        ctx.Ideas.Add(BuildIdea("i1", "t1"));
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        await ideaRepository.DeleteIdea("i1");
 
        var idea = await ctx.Ideas.FirstAsync();
        Assert.True(idea.IsSoftDeleted);
        Assert.NotNull(idea.DeletedAt);
    }
 
    [Fact]
    public async Task GetAllIdeas_ExcludesSoftDeleted()
    {
        var ctx = BuildContext();
        ctx.Ideas.Add(BuildIdea("i1", "t1", softDeleted: false));
        ctx.Ideas.Add(BuildIdea("i2", "t1", softDeleted: true));
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var result = await ideaRepository.GetAllIdeas();
 
        Assert.Single(result);
        Assert.Equal("i1", result.First().Id);
    }
 
    [Fact]
    public async Task Count_ReturnsCorrectCount()
    {
        var ctx = BuildContext();
        ctx.Ideas.Add(BuildIdea("i1", "t1"));
        ctx.Ideas.Add(BuildIdea("i2", "t1"));
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var count = await ideaRepository.Count();
 
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task GetIdeasPaginated_ReturnsCorrectPage()
    {
        var ctx = BuildContext();
        for (int i = 1; i <= 5; i++)
            ctx.Ideas.Add(new Idea
            {
                Id = $"i{i}",
                TopicId = "t1",
                Title = $"Idea {i}",
                Description = "Test desc",
                IsSoftDeleted = false,
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var result = (await ideaRepository.GetIdeasPaginated(2, 2, "desc")).ToList();
 
        Assert.Equal(2, result.Count);
    }
 
    [Fact]
    public async Task UpdateIdea_UpdatesFieldsCorrectly()
    {
        var ctx = BuildContext();
        ctx.Ideas.Add(BuildIdea("i1", "t1"));
        await ctx.SaveChangesAsync();
        var ideaRepository = new IdeaRepositoryImpl(ctx);
 
        var updated = await ideaRepository.UpdateIdea(new Idea { Id = "i1", Title = "New Title", Description = "New Desc" });
 
        Assert.Equal("New Title", updated.Title);
        Assert.Equal("New Desc", updated.Description);
    }
}