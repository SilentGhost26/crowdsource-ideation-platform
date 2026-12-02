using System.ComponentModel.DataAnnotations;

namespace API.Application.Dto.Votes;

public class SubmitVoteRequestDto
{
    [Required]
    public string Status { get; set; } = null!;
}
