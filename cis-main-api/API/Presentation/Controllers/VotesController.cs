using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using API.Application.Dto.Votes;
using API.Application.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Controllers;

[ApiController]
[Route("api/ideas/{ideaId}/votes")]
[Authorize]
public class VotesController(IVoteService voteService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SubmitVote(string ideaId, [FromBody] SubmitVoteRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await voteService.SubmitVoteAsync(ideaId, request, cancellationToken);
            return Created($"/api/ideas/{ideaId}/votes", result);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        catch (ArgumentException ex) { return UnprocessableEntity(new { message = ex.Message }); }
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveVote(string ideaId, CancellationToken cancellationToken)
    {
        try
        {
            await voteService.RemoveVoteAsync(ideaId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
