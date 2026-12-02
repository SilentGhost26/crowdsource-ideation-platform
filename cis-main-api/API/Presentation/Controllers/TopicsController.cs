using API.Application.Dto;
using API.Application.Dto.Ideas;
using API.Application.Dto.Topics;
using API.Application.Exceptions;
using API.Application.services;
using API.Application.services.Impl;
using Docker.DotNet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace API.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TopicsController(ITopicService topicService, IIdeaService ideaService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTopic([FromBody] TopicCreateRequestDto request, CancellationToken cancellationToken)
    {
        var result = await topicService.CreateTopicAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTopicById), new { id = result.Id }, result);
    }

    [HttpPost("{topicId}/ideas")]
    public async Task<IActionResult> CreateIdea([FromRoute] string topicId, [FromBody] IdeaCreateRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await ideaService.CreateIdeaAsync(topicId, request, cancellationToken);
            // Assuming GetIdeaById exists in IdeasController
            return Created($"/api/ideas/{result.Id}", result);
        }
        catch (TopicNotActiveException ex) { return NotFound(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return UnprocessableEntity(new { message = ex.Message }); }
        catch (TopicNotFoundException ex) { return NotFound(new { message = ex.Message}); }
    }

    [HttpGet(Name = "GetTopics")]
    public async Task<IActionResult> GetTopics(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? status = null, [FromQuery] string? sortByCreatedAt = "desc",
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;

        var result = await topicService.GetTopicsPaginatedAsync(pageNumber, pageSize, status, sortByCreatedAt, cancellationToken);

        result.Links.Add("self", CreateTopicsResourceUri(pageNumber, pageSize, status, sortByCreatedAt));
        if (pageNumber < result.TotalPages)
            result.Links.Add("next", CreateTopicsResourceUri(pageNumber + 1, pageSize, status, sortByCreatedAt));
        if (pageNumber > 1)
            result.Links.Add("prev", CreateTopicsResourceUri(pageNumber - 1, pageSize, status, sortByCreatedAt));

        return Ok(result);
    }
    
    [HttpGet("{topicId}/ideas", Name = "GetIdeasByTopic")]
    public async Task<IActionResult> GetIdeasByTopic(
        [FromRoute] string topicId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortByCreatedAt = "desc",
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 10;

        try
        {
            var result = await ideaService.GetIdeasByTopicAsync(topicId, pageNumber, pageSize, sortByCreatedAt, cancellationToken);

            result.Links.Add("self", CreateIdeasByTopicResourceUri(topicId, pageNumber, pageSize, sortByCreatedAt));
            if (pageNumber < result.TotalPages)
                result.Links.Add("next", CreateIdeasByTopicResourceUri(topicId, pageNumber + 1, pageSize, sortByCreatedAt));

            if (pageNumber > 1)
                result.Links.Add("prev", CreateIdeasByTopicResourceUri(topicId, pageNumber - 1, pageSize, sortByCreatedAt));

            return Ok(result);
        }
        catch (TopicNotActiveException ex) { return NotFound(new { message = ex.Message }); }
        catch (TopicNotFoundException ex) { return NotFound(new { message = ex.Message}); }
    }

    //Helper for URi Creation for Ideas by Topic
    private string CreateIdeasByTopicResourceUri(string topicId, int pageNumber, int pageSize, string? sortByCreatedAt)
    {
        return Url.Link("GetIdeasByTopic", new { topicId, pageNumber, pageSize, sortByCreatedAt })!;
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllTopics(CancellationToken cancellationToken = default)
    {
        return Ok(await topicService.GetCompleteTopicListAsync(cancellationToken));
    }

    [HttpGet("{id}", Name = "GetTopicById")]
    public async Task<IActionResult> GetTopicById(string id, CancellationToken cancellationToken)
    {
        try { return Ok(await topicService.GetTopicByIdAsync(id, cancellationToken)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTopic(string id, [FromBody] TopicUpdateRequestDto request)
    {
        try
        {
            var result = await topicService.UpdateTopicAsync(id, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTopic(string id, CancellationToken cancellationToken)
    {
        try
        {
            await topicService.DeleteTopicAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return StatusCode(403, new { message = ex.Message }); }
    }

    private string CreateTopicsResourceUri(int pageNumber, int pageSize, string? status, string? sortByCreatedAt)
    {
        return Url.Link("GetTopics", new { pageNumber, pageSize, status, sortByCreatedAt })!;
    }
}
