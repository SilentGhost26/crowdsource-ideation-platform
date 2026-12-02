namespace API.Domain.Entities;

public class Idea
{
    public string Id { get; set; } = null!;
    public string TopicId { get; set; } = null!;
    public string? UserId { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsAnonymous { get; set; }
    public bool IsSoftDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public virtual List<Vote> Votes { get; set; } = new List<Vote>();
    public virtual Topic? Topic { get; set; }
    public virtual User? User { get; set; }
}