namespace AdminPlatform.Identity.Application.DTOs;

public class BaseSearchDto
{
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 20;
    public string? Keyword { get; set; }  // general purpose search term
    public string? SortColumn { get; set; }
    public string? SortDirection { get; set; } = "DESC"; // or ASC
}
