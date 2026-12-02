using System.ComponentModel.DataAnnotations;

namespace API.Application.Dto.Ideas;

public class UpdateIdeaRequest
{
    [Required]
    [MaxLength(255)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }
}