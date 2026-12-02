namespace API.Application.Dto.Votes;

public class VoteResponseDto
{
    public string Id { get; set; } = null!;
    public string IdeaId { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string Status { get; set; } = null!;
}
