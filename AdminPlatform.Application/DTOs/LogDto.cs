using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminPlatform.Identity.Application.DTOs;

public class LogDto
{
    public int Id { get; set; }
    public string LogLevel { get; set; } = "Information"; // Info, Warning, Error
    public string ShortMessage { get; set; } = string.Empty;
    public string? FullMessage { get; set; }
    public string? IpAddress { get; set; }
    public string? PageUrl { get; set; }
    public string? ReferrerUrl { get; set; }
    public string? UserName { get; set; }
    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
}
