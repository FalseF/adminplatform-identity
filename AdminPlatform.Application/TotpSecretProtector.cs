using Microsoft.AspNetCore.DataProtection;

namespace AdminPlatform.Identity.Application;

public class TotpSecretProtector
{
    private readonly IDataProtector _protector;

    public TotpSecretProtector(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("TOTP_SECRET");
    }

    public string Protect(string value) => _protector.Protect(value);
    public string Unprotect(string value) => _protector.Unprotect(value);
}
