using System;
using API.Domain.Entities;

namespace API.Domain.Repository;

public interface ITopicRepository
{
    Task<Topic> CreateTopic(Topic topic, CancellationToken cancellationToken = default);
    Task<IEnumerable<Topic>> GetTopicsPaginated(int pageNumber, int pageSize, string? status, string? sortByCreatedAt, CancellationToken cancellationToken = default);
    Task<IEnumerable<Topic>> GetAllTopics(CancellationToken cancellationToken = default);
    Task<Topic> GetById(string topicId, CancellationToken cancellationToken = default);
    Task<Topic> UdateTopic(Topic topic, CancellationToken cancellationToken = default);
    Task DeleteTopicById(string topicId, CancellationToken cancellationToken);
    Task<int> Count(CancellationToken cancellationToken);
    Task<IEnumerable<Topic>> GetTopTopics(int limit = 10, CancellationToken cancellationToken = default);
}
