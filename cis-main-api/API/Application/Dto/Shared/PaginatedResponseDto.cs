using System.Collections.Generic;

namespace API.Application.Dto.Shared;

public class PaginatedResponseDto<T>
{
    public List<T> Items { get; set; } = new();

    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => TotalCount == 0 ? 0 : (TotalCount + PageSize - 1) / PageSize;

    public Dictionary<string, string> Links { get; set; } = new();
}