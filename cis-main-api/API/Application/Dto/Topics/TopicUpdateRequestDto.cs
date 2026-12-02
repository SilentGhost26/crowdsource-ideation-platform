using System.ComponentModel.DataAnnotations;

namespace API.Application.Dto.Topics;

public class TopicUpdateRequestDto
{
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Status { get; set; }
}