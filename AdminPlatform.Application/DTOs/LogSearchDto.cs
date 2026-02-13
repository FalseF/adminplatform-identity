namespace AdminPlatform.Identity.Application.DTOs;

public class LogSearchDto : BaseSearchDto
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Level { get; set; }
    public string? Message { get; set; }
}
