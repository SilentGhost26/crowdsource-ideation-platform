using System;

namespace API.Application.Dto.Ideas;

public class StatIdeaResponseDto
{
    public string Id { get; set; } = null!;
    public string TopicId { get; set; } = null!;
    public string? UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int VotesCount { get; set; }
}
