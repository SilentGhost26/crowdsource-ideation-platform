using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using API.Application.Dto.Ideas;
using API.Application.Dto.Shared;

namespace API.Application.services;

public interface IIdeaService
{
    Task<IdeaResponseDto> CreateIdeaAsync(string topicId, IdeaCreateRequestDto request, CancellationToken cancellationToken = default);
    Task<PaginatedResponseDto<IdeaResponseDto>> GetAllIdeasAsync(int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default);
    Task<PaginatedResponseDto<IdeaResponseDto>> GetIdeasByTopicAsync(string topicId, int pageNumber, int pageSize, string? sortByCreatedAt, CancellationToken cancellationToken = default);
    Task<List<IdeaResponseDto>> GetCompleteIdeaListAsync(CancellationToken cancellationToken = default);
    Task<IdeaResponseDto> GetIdeaByIdAsync(string ideaId, CancellationToken cancellationToken = default);
    Task<IdeaResponseDto> UpdateIdeaAsync(string ideaId, UpdateIdeaRequest request, CancellationToken cancellationToken = default);
    Task DeleteIdeaAsync(string ideaId, CancellationToken cancellationToken = default);
}
