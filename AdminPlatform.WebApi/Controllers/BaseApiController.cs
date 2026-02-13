using AdminPlatform.Identity.WebApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace AdminPlatform.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult Success<T>(T data, string message = "Success")
    {
        return Ok(new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        });
    }

    protected IActionResult Fail(string message, int statusCode = 400)
    {
        return StatusCode(statusCode, new ApiResponse<string>
        {
            Success = false,
            Message = message,
            Data = null
        });
    }
}
