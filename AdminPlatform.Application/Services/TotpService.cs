
using OtpNet;

namespace AdminPlatform.Identity.Application.Services;

public class TotpService
{
    private const int StepSeconds = 90;
    private const int MaxAttempts = 5;

    public string GenerateOtp(string secret)
    {
        var totp = new Totp(
            Base32Encoding.ToBytes(secret),
            step: StepSeconds,
            totpSize: 6
        );

        return totp.ComputeTotp();
    }

    public bool VerifyOtp(
        string secret,
        string otp,
        long? lastUsedStep,
        out long currentStep)
    {

        var totp = new Totp(
            Base32Encoding.ToBytes(secret),
            step: StepSeconds,
            totpSize: 6
        );

        var valid = totp.VerifyTotp(
            otp,
            out currentStep,
            new VerificationWindow(previous: 1, future: 1)
        );

        if (!valid) return false;

        // replay attack prevention
        if (lastUsedStep.HasValue && currentStep <= lastUsedStep.Value)
            return false;

        return true;
    }
}

