namespace AdminPlatform.Identity.WebApi.Model;

public class ApiResponse<T>
{
    public string Message { get; set; } = "";
    public T Data { get; set; } = default!;
    public bool Success { get; set; } = true;
}
