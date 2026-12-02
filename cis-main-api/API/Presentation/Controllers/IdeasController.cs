using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using API.Application.Dto.Ideas;
using API.Application.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IdeasController(IIdeaService ideaService) : ControllerBase
{
    [HttpGet(Name = "GetIdeas")]
    public async Task<IActionResult> GetIdeas(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? sortByCreatedAt = "desc", CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;

        var result = await ideaService.GetAllIdeasAsync(pageNumber, pageSize, sortByCreatedAt, cancellationToken);

        // HATEOAS
        result.Links.Add("self", CreateIdeasResourceUri(pageNumber, pageSize, sortByCreatedAt));
        if (pageNumber < result.TotalPages)
            result.Links.Add("next", CreateIdeasResourceUri(pageNumber + 1, pageSize, sortByCreatedAt));
        if (pageNumber > 1)
            result.Links.Add("prev", CreateIdeasResourceUri(pageNumber - 1, pageSize, sortByCreatedAt));

        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllIdeas(CancellationToken cancellationToken = default)
    {
        return Ok(await ideaService.GetCompleteIdeaListAsync(cancellationToken));
    }

    [HttpGet("{id}", Name = "GetIdeaById")]
    public async Task<IActionResult> GetIdeaById(string id, CancellationToken cancellationToken)
    {
        try { return Ok(await ideaService.GetIdeaByIdAsync(id, cancellationToken)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateIdea(string id, [FromBody] UpdateIdeaRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await ideaService.UpdateIdeaAsync(id, request, cancellationToken)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return StatusCode(403, new { message = ex.Message }); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIdea(string id, CancellationToken cancellationToken)
    {
        try
        {
            await ideaService.DeleteIdeaAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return StatusCode(403, new { message = ex.Message }); }
    }

    private string CreateIdeasResourceUri(int pageNumber, int pageSize, string? sortByCreatedAt)
    {
        return Url.Link("GetIdeas", new { pageNumber, pageSize, sortByCreatedAt })!;
    }
}