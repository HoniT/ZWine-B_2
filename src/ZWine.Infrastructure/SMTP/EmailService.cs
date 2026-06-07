
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using ZWine.Application.Interfaces.SMTP;

namespace ZWine.Infrastructure.SMTP;
public class EmailService : IEmailService
{
    private readonly string _email;
    private readonly string _password;
    public EmailService(IConfiguration config)
    {
        _email = config["SMTP:Email"]!;
        _password = config["SMTP:Password"]!;
    }

    public async Task SendEmail(string subject, string body, string email)
    {
        using var mail = new MailMessage();
        mail.From = new MailAddress(_email, "ZWine");
        mail.IsBodyHtml = true;
        mail.Subject = subject;
        mail.To.Add(email);
        mail.Body = body;

        var smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            EnableSsl = true,
            Credentials = new NetworkCredential(_email, _password),
        };

        await smtpClient.SendMailAsync(mail);
    }
}