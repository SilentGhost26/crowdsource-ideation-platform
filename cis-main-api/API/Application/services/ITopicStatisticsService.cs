using System;
using API.Application.Dto;
using API.Application.Dto.Topics;

namespace API.Application.services;

public interface ITopicStatisticService
{
    Task<List<TopicResponseDto>> GetTopStatistics (int limit, CancellationToken cancellationToken);
}
