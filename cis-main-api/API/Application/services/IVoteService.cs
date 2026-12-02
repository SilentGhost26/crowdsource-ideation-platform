using System.Threading;
using System.Threading.Tasks;
using API.Application.Dto.Votes;

namespace API.Application.services;

public interface IVoteService
{
    Task<VoteResponseDto> SubmitVoteAsync(string ideaId, SubmitVoteRequestDto request, CancellationToken cancellationToken = default);
    Task RemoveVoteAsync(string ideaId, CancellationToken cancellationToken = default);
}
