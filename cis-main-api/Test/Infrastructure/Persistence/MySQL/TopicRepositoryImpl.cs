using API.Domain.Entities;
using API.Infrastructure.DbContext;
using API.Infrastructure.Persistence.MySQL;
using Microsoft.EntityFrameworkCore;
using Xunit;
 
namespace Test.Infrastructure.Persistence.MySQL;

public class TopicRepositoryImplTests
{
private static CisDbContext BuildContext() =>
        new(new DbContextOptionsBuilder<CisDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
 
    private static Topic BuildTopic(string id, string status, bool softDeleted = false) => new()
    {
        Id = id,
        Title = $"Topic {id}",
        Description = "Desc",
        UserId = "user-1",
        AllowComments = true,   
        AllowIdeas = true, 
        Status = status,
        IsSoftDeleted = softDeleted,
        CreatedAt = DateTime.UtcNow
    };
 
    [Fact]
    public async Task CreateTopic_SavesAndReturnsTopic()
    {
        var context = BuildContext();
        var topicRepository = new TopicRepositoryImpl(context);
        var topic = BuildTopic("t1", "DRAFT");
 
        var result = await topicRepository.CreateTopic(topic);
 
        Assert.NotNull(result);
        Assert.Equal("t1", result.Id);
        Assert.Equal(1, await context.Topics.CountAsync());
    }
 
    [Fact]
    public async Task GetById_WhenExists_ReturnsTopic()
    {
        var context = BuildContext();
        context.Topics.Add(BuildTopic("t1", "ACTIVE"));
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);
 
        var result = await topicRepository.GetById("t1");
 
        Assert.NotNull(result);
        Assert.Equal("t1", result.Id);
    }
 
    [Fact]
    public async Task GetById_WhenSoftDeleted_ReturnsNull()
    {
        var context = BuildContext();
        context.Topics.Add(BuildTopic("t1", "ACTIVE", softDeleted: true));
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);
 
        var result = await topicRepository.GetById("t1");
 
        Assert.Null(result);
    }
 
    [Fact]
    public async Task DeleteTopicById_SetsSoftDeletedAndDeletedAt()
    {
        var context = BuildContext();
        context.Topics.Add(BuildTopic("t1", "ACTIVE"));
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);
 
        await topicRepository.DeleteTopicById("t1", CancellationToken.None);
 
        var topic = await context.Topics.FirstAsync();
        Assert.True(topic.IsSoftDeleted);
        Assert.NotNull(topic.DeletedAt);
    }
 
    [Fact]
    public async Task GetAllTopics_ExcludesSoftDeleted()
    {
        var context = BuildContext();
        context.Topics.Add(BuildTopic("t1", "ACTIVE", softDeleted: false));
        context.Topics.Add(BuildTopic("t2", "ACTIVE", softDeleted: true));
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);
 
        var result = await topicRepository.GetAllTopics();
 
        Assert.Single(result);
        Assert.Equal("t1", result.First().Id);
    }
 
    [Fact]
    public async Task Count_ReturnsCorrectCount()
    {
        var context = BuildContext();
        context.Topics.Add(BuildTopic("t1", "ACTIVE"));
        context.Topics.Add(BuildTopic("t2", "DRAFT"));
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);
 
        var count = await topicRepository.Count(CancellationToken.None);
 
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task GetTopicsPaginated_FiltersAndPaginates()
    {
        var context = BuildContext();
        for (int i = 1; i <= 5; i++)
            context.Topics.Add(new Topic
            {
                Id = $"t{i}",
                Title = $"T{i}",
                Description = "Desc",
                UserId = "u1",
                Status = "ACTIVE",
                AllowComments = true,
                AllowIdeas = true,
                IsSoftDeleted = false,
                CreatedAt = DateTime.UtcNow.AddMinutes(i)
            });

        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);

        var result = (await topicRepository.GetTopicsPaginated(1, 3, "ACTIVE", "desc")).ToList();

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task UdateTopic_UpdatesFieldsCorrectly()
    {
        var context = BuildContext();
        context.Topics.Add(BuildTopic("t1", "DRAFT"));
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);
 
        var updated = await topicRepository.UdateTopic(new Topic { Id = "t1", Title = "New Title", Status = "ACTIVE" });
 
        Assert.Equal("New Title", updated.Title);
        Assert.Equal("ACTIVE", updated.Status);
    }

    [Fact]
    public async Task GetTopTopics_ReturnsOrderedByIdeasCount()
    {
        var context = BuildContext();
        var t1 = BuildTopic("t1", "ACTIVE");
        var t2 = BuildTopic("t2", "ACTIVE");

        t1.Ideas = new List<Idea> { new() { Id = "i1", TopicId = "t1", Title = "I1", Description = "Test", IsSoftDeleted = false } };
        t2.Ideas = new List<Idea>();

        context.Topics.Add(t1);
        context.Topics.Add(t2);
        await context.SaveChangesAsync();
        var topicRepository = new TopicRepositoryImpl(context);

        var result = (await topicRepository.GetTopTopics(2)).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("t1", result[0].Id);
    }
}
