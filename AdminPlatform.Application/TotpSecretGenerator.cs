using OtpNet;

namespace AdminPlatform.Identity.Application;

public class TotpSecretGenerator
{
    public static string Generate()
    {
        var key = KeyGeneration.GenerateRandomKey(20); // 160-bit
        return Base32Encoding.ToString(key);
    }
}
