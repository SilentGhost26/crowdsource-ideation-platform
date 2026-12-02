using API.Application.Constants;
using API.Application.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mysqlx.Crud;

namespace API.Presentation.Controllers
{
    [Route("api/stats")]
    [ApiController]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Auditor}")]
    public class StatisticsController(ITopicStatisticService topicStatisticsService, IIdeaStatisticsService ideaStatisticsService) : ControllerBase
    {
        
        [HttpGet("top-topics")]
        public async Task<ActionResult> GetTopTopics([FromQuery] int limit = 10, CancellationToken cancellationToken = default)
        {
            return Ok(await topicStatisticsService.GetTopStatistics(limit, cancellationToken));
        }

        [HttpGet("top-ideas")]
        public async Task<ActionResult> GetTopIdeas([FromQuery] string? topicId = null, [FromQuery] int limit = 10, CancellationToken cancellationToken = default)
        {
            return Ok(await ideaStatisticsService.GetTopIdeas(topicId, limit, cancellationToken));
        }

    }
}
