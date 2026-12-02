using System;
using API.Application.Dto.Ideas;

namespace API.Application.services;

public interface IIdeaStatisticsService
{
    Task<List<StatIdeaResponseDto>> GetTopIdeas(string? topicId, int limit, CancellationToken cancellationToken);
}
