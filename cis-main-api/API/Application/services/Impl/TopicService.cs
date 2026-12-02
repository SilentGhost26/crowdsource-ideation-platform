using API.Application.Dto.Shared;
using API.Application.Dto.Topics;
using API.Domain.Entities;
using API.Domain.Repository;

namespace API.Application.services.Impl;

public class TopicService(ITopicRepository topicRepository, ICurrentUserService currentUserService) : ITopicService
{
    public async Task<TopicResponseDto> CreateTopicAsync(TopicCreateRequestDto request, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId)) throw new UnauthorizedAccessException("User is not authenticated.");

        var topic = new Topic
        {
            Id = Guid.  NewGuid().ToString(),
            Title = request.Title,
            Description = request.Description,
            UserId = userId,
            Status = request.PublishImmediately ? "ACTIVE" : "DRAFT",
            IsSoftDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        return MapToDto(await topicRepository.CreateTopic(topic, cancellationToken));
    }

    public async Task<PaginatedResponseDto<TopicResponseDto>> GetTopicsPaginatedAsync(
        int pageNumber, int pageSize, string? status, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var topics = await topicRepository.GetTopicsPaginated(pageNumber, pageSize, status, sortByCreatedAt, cancellationToken);

        return new PaginatedResponseDto<TopicResponseDto>
        {
            TotalCount = await topicRepository.Count(cancellationToken),
            PageNumber = pageNumber,
            PageSize = pageSize,
            Items = topics.Select(MapToDto).ToList()
        };
    }

    public async Task<List<TopicResponseDto>> GetCompleteTopicListAsync(CancellationToken cancellationToken = default)
    {
        var topics = await topicRepository.GetAllTopics(cancellationToken);
        return topics.Select(MapToDto).ToList();
    }

    public async Task<TopicResponseDto> GetTopicByIdAsync(string topicId, CancellationToken cancellationToken = default)
    {
        var topic = await topicRepository.GetById(topicId, cancellationToken);
        if (topic == null) throw new KeyNotFoundException($"Topic with ID {topicId} does not exist.");
        return MapToDto(topic);
    }

    public async Task<TopicResponseDto> UpdateTopicAsync(string topicId, TopicUpdateRequestDto request, CancellationToken cancellationToken = default)
    {
        var topic = await topicRepository.GetById(topicId, cancellationToken);

        string? status = request.Status?.ToUpper();

  
        if (topic == null)
            throw new KeyNotFoundException($"Topic with ID {topicId} not found.");


        if (topic.UserId != currentUserService.UserId && !currentUserService.IsAdmin)
            throw new UnauthorizedAccessException("You do not have permission to update this topic.");


        if (status != null && status != "DRAFT" && status != "ACTIVE")
            throw new ArgumentException("Invalid status value. Allowed values are 'DRAFT' or 'ACTIVE'.");

        if (topic.Status != "DRAFT" && status == "DRAFT")
            throw new InvalidOperationException("A published topic cannot be changed back to DRAFT.");

        topic.Title = request.Title ?? topic.Title;
        topic.Description = request.Description ?? topic.Description;
        topic.Status = status ?? topic.Status;
        topic.UpdatedAt = DateTime.UtcNow;

        topic = await topicRepository.UdateTopic(topic, cancellationToken);

        return new TopicResponseDto
        {
            Id = topic.Id,
            Title = topic.Title,
            Description = topic.Description,
            Status = topic.Status.ToUpper(),
        };
    }

    public async Task DeleteTopicAsync(string topicId, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        var topic = await topicRepository.GetById(topicId, cancellationToken);

        if (topic == null)
        {
            throw new KeyNotFoundException("The topic does not exist.");
        }

        if (topic.UserId != userId && !currentUserService.IsAdmin)
        {
            throw new UnauthorizedAccessException("You do not have permission to delete this topic.");
        }

        await topicRepository.DeleteTopicById(topicId, cancellationToken);
    }

    private static TopicResponseDto MapToDto(Topic topic) => new()
    {
        Id = topic.Id,
        Title = topic.Title,
        Description = topic.Description,
        UserId = topic.UserId,
        Status = topic.Status
    };
}