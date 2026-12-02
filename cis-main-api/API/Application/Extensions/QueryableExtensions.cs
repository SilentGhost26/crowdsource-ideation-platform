using API.Application.Dto.Shared;
using Microsoft.EntityFrameworkCore;

namespace API.Application.Extensions;

public static class QueryableExtensions
{
    public static async Task<PaginatedResponseDto<TDto>> ToPaginatedResponseAsync<TEntity, TDto>(
        this IQueryable<TEntity> query,
        int pageNumber,
        int pageSize,
        Func<TEntity, TDto> mapFunc,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);    

        return new PaginatedResponseDto<TDto>
        {
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            Items = items.Select(mapFunc).ToList()
        };
    }
}