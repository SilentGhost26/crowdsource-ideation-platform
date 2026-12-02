namespace API.Application.Dto.Topics;

public class TopicResponseDto
{
    public string Id { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string UserId { get; set; } = null!;
    public string Status { get; set; } = null!;
}