namespace API.Application.Dto.Ideas;

public class IdeaResponseDto
{
    public string Id { get; set; } = null!;
    public string TopicId { get; set; } = null!;
    public string? UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsAnonymous { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
