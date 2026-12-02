using System.ComponentModel.DataAnnotations;
using API.Application.Dto.Ideas;
using API.Domain.Repository;

namespace API.Application.services.Impl;

public class IdeaStatisticsService(IIdeaRepository ideaRepository, ITopicRepository topicRepository) : IIdeaStatisticsService
{
    public async Task<List<StatIdeaResponseDto>> GetTopIdeas(string? topicId, int limit = 10, CancellationToken cancellationToken = default)
    {
        var topic = await topicRepository.GetById(topicId, cancellationToken);
        var ideas = await ideaRepository.GetTopIdeas(topicId, limit, cancellationToken);
        if (topicId != null && ideas == null)
        {
            return [];
        }
        var response = new List<StatIdeaResponseDto>();
    
        foreach (var i in ideas)
        {
            var voteQuantity = await ideaRepository.CountVotesByIdea(i.Id, cancellationToken);
            response.Add(new StatIdeaResponseDto
            {
                Id = i.Id,
                TopicId = i.TopicId,
                UserId = (topic == null || !topic.IsAnonymous) ? i.UserId : null,
                Title = i.Title,
                Description = i.Description,
                VotesCount = voteQuantity
            });
        }
        
        return response;
    }
}
