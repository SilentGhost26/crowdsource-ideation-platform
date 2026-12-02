using API.Application.Dto.Topics;
using API.Domain.Repository;

namespace API.Application.services.Impl;

public class TopicStatisticsService(ITopicRepository topicRepository) : ITopicStatisticService
{
    public async Task<List<TopicResponseDto>> GetTopStatistics(int limit = 10, CancellationToken cancellationToken = default)
    {
        var response = await topicRepository.GetTopTopics(limit, cancellationToken);

        return response.Select(i => new TopicResponseDto
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            UserId = i.UserId,
            Status = i.Status
        })
        .ToList();
    }
}
