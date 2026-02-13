

using AdminPlatform.Identity.Application.DTOs;

namespace AdminPlatform.Identity.Application.Interfaces.IServices;

public interface ILogService
{
    Task<PagedResultDto<LogDto>> SearchAsync(LogSearchDto model);
    Task<PagedResultDto<LogDto>> Search2Async(LogSearchDto dto);// this search used sp for get data
    Task<LogDto> GetByIdAsync(int id);
    Task<string> DeleteAsync(int id);
    Task<string> DeleteSelectedAsync(int[] ids);
    Task<string> ClearAsync();

    Task InformationAsync(string message, Exception? ex = null, string? user = null);
    Task WarningAsync(string message, Exception? ex = null, string? user = null);
    Task ErrorAsync(string message, Exception? ex = null, string? user = null);
}
