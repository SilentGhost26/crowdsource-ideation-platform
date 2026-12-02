using System.ComponentModel.DataAnnotations;

namespace API.Application.Dto.Ideas;

public class IdeaCreateRequestDto
{
    [Required (ErrorMessage = "Title is required.")]
    [MaxLength(255, ErrorMessage = "Title cannot exceed 255 characters.")]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }
    
    public bool IsAnonymous { get; set; } = false;
}
