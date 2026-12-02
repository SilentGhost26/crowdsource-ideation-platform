using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using API.Application.Dto.Topics;
using API.Application.Dto.Shared;

namespace API.Application.services;

public interface ITopicService
{
    Task<TopicResponseDto> CreateTopicAsync(TopicCreateRequestDto request, CancellationToken cancellationToken = default);
    Task<PaginatedResponseDto<TopicResponseDto>> GetTopicsPaginatedAsync(int pageNumber, int pageSize, string? status, string? sortByCreatedAt, CancellationToken cancellationToken = default);
    Task<List<TopicResponseDto>> GetCompleteTopicListAsync(CancellationToken cancellationToken = default);
    Task<TopicResponseDto> GetTopicByIdAsync(string topicId, CancellationToken cancellationToken = default);
    Task<TopicResponseDto> UpdateTopicAsync(string topicId, TopicUpdateRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteTopicAsync(string topicId, CancellationToken cancellationToken = default);
}