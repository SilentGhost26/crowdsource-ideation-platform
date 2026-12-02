using API.Application.Dto.Ideas;
using API.Application.Dto.Shared;
using API.Domain.Entities;
using API.Application.Exceptions;
using API.Domain.Repository;

namespace API.Application.services.Impl;

public class IdeaService(IIdeaRepository ideaRepository, ITopicRepository topicRepository, ICurrentUserService currentUserService) : IIdeaService
{
    public async Task<IdeaResponseDto> CreateIdeaAsync(string topicId, IdeaCreateRequestDto request, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var topic = await topicRepository.GetById(topicId, cancellationToken);
        if (topic == null) throw new TopicNotFoundException($"Topic with ID {topicId} does not exist.");
        if (topic.Status != "ACTIVE") throw new TopicNotActiveException($"Topic with ID {topicId} is not active.");

        var idea = new Idea
        {
            Id = Guid.NewGuid().ToString(),
            TopicId = topicId,
            UserId = request.IsAnonymous ? null : userId,
            Title = request.Title,
            Description = request.Description,
            IsAnonymous = request.IsAnonymous,
            CreatedAt = DateTime.UtcNow,
            IsSoftDeleted = false
        };

        return MapToDto(await ideaRepository.CreateIdea(idea, cancellationToken));
    }

    public async Task<PaginatedResponseDto<IdeaResponseDto>> GetAllIdeasAsync(
        int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var ideas = await ideaRepository.GetIdeasPaginated(pageNumber, pageSize, sortByCreatedAt, cancellationToken);

        return new PaginatedResponseDto<IdeaResponseDto>
        {
            TotalCount = await ideaRepository.Count(cancellationToken),
            PageNumber = pageNumber,
            PageSize = pageSize,
            Items = ideas.Select(MapToDto).ToList()
        };     
    }

    public async Task<List<IdeaResponseDto>> GetCompleteIdeaListAsync(CancellationToken cancellationToken = default)
    {
        var items = await ideaRepository.GetAllIdeas(cancellationToken);
        return items.Select(MapToDto).ToList();
    }

    public async Task<IdeaResponseDto> GetIdeaByIdAsync(string ideaId, CancellationToken cancellationToken = default)
    {
        var idea = await ideaRepository.GetById(ideaId);
        if (idea == null) throw new KeyNotFoundException($"Idea with ID {ideaId} does not exist.");
        return MapToDto(idea);
    }

    public async Task<PaginatedResponseDto<IdeaResponseDto>> GetIdeasByTopicAsync(string topicId, int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default)
    {
        var topicExists = await topicRepository.GetById(topicId);
        if (topicExists == null) throw new TopicNotFoundException(topicId);
        
        var ideas = await ideaRepository.GetIdeasByTopicId(topicId, pageNumber, pageSize, sortByCreatedAt, cancellationToken);

        return new PaginatedResponseDto<IdeaResponseDto>
        {
            TotalCount = await ideaRepository.Count(cancellationToken),
            PageNumber = pageNumber,
            PageSize = pageSize,
            Items = ideas.Select(MapToDto).ToList()
        };  
    }

    public async Task<IdeaResponseDto> UpdateIdeaAsync(string ideaId, UpdateIdeaRequest request, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        var idea = await ideaRepository.GetById(ideaId, cancellationToken);

        if (idea == null) throw new KeyNotFoundException("The idea does not exist.");

        if (idea.UserId != userId && !currentUserService.IsAdmin)
            throw new UnauthorizedAccessException("You do not have permission to modify this idea.");

        idea.Title = request.Title;
        idea.Description = request.Description;
        idea.UpdatedAt = DateTime.UtcNow;

        await ideaRepository.UpdateIdea(idea, cancellationToken);
        return MapToDto(idea);
    }

    public async Task DeleteIdeaAsync(string ideaId, CancellationToken cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        var idea = await ideaRepository.GetById(ideaId);

        if (idea == null) throw new KeyNotFoundException("The idea does not exist.");

        if (idea.UserId != userId && !currentUserService.IsAdmin)
            throw new UnauthorizedAccessException("You do not have permission to delete this idea.");

        await ideaRepository.DeleteIdea(ideaId, cancellationToken);
    }

    private static IdeaResponseDto MapToDto(Idea idea) => new()
    {
        Id = idea.Id,
        TopicId = idea.TopicId,
        UserId = idea.IsAnonymous ? null : idea.UserId,
        Title = idea.Title,
        Description = idea.Description,
        IsAnonymous = idea.IsAnonymous,
        CreatedAt = idea.CreatedAt,
        UpdatedAt = idea.UpdatedAt
    };
}