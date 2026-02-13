
using System.Net.Mail;
using System.Net;
using AdminPlatform.Identity.Application.Interfaces.IServices;
using Microsoft.Extensions.Configuration;

namespace AdminPlatform.Identity.Application.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOtpAsync(string to, string otp)
    {
        Console.WriteLine(otp);
        var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(
               // _config["Gmail:Email"],
                //_config["Gmail:AppPassword"]
                "readulofficial.com@gmail.com",
                "01767862n"
            ),
            EnableSsl = true
        };

        var mail = new MailMessage(
           // _config["Gmail:Email"],
           "readulofficial.com@gmail.com",
            to,
            "Your OTP Code",
            $"Your OTP is {otp}. It will expire in 2 minutes."
        );

       // await smtp.SendMailAsync(mail);
    }
}
