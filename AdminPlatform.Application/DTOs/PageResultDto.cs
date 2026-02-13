namespace AdminPlatform.Identity.Application.DTOs;

public class PagedResultDto<TDto>
{
    public int TotalCount { get; set; }
    public IEnumerable<TDto> Items { get; set; } = Enumerable.Empty<TDto>();
}
