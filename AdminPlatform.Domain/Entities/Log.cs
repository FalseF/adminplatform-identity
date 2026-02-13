using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminPlatform.Identity.Domain.Entities;

[Table("logs")]
public class Log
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

public enum LogLevel
{
    Debug = 10,
    Information = 20,
    Warning = 30,
    Error = 40,
    Fatal = 50
}
