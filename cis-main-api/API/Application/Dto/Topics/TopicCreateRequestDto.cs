using System.ComponentModel.DataAnnotations;

namespace API.Application.Dto.Topics;

public class TopicCreateRequestDto
{
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public bool PublishImmediately { get; set; }
}