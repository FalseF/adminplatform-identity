namespace AdminPlatform.Identity.Application.DTOs.Auth;

public class VerifyOtpRequestDto
{
    public int UserId { get; set; }
    public string Otp { get; set; } = null!;
    public string Email { get; set; } = null!;

}
public class ResendOtpRequestDto
{
    public int UserId { get; set; }
    public string Email { get; set; } = null!;

}
