using Microsoft.Extensions.Configuration;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.SMTP;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Emails;
using ZWine.Domain.Entities.Users;

namespace ZWine.Application.Features.Auth.Services;

public class AuthEmailService : IAuthEmailService
{
    private readonly IEmailService _email;
    private readonly IEmailTemplateService _template;
    private readonly IConfiguration _config;
    private readonly IDataContext _db;
    public AuthEmailService(
        IEmailService email,
        IEmailTemplateService template,
        IConfiguration config,
        IDataContext db)
    {
        _email = email;
        _template = template;
        _config = config;
        _db = db;
    }

    private const int LOCKOUT_MINUTES = 15;
    private const int WARNING_BURST_COUNT = 3;
    private const int PASS_RESET_BURST_COUNT = 3;
    public async Task SendEmailVerificationAsync(User user, string code)
    {
        var verificationLink = $"{_config["App:FrontendUrl"]}/auth/verification/{user.Email.Value}/{code}";
        var template = new EmailVerificationModel(
            verificationLink,
            user.FirstName,
            code
        );
        string emailHtml = await _template.GenerateEmailAsync("Auth/EmailVerification.cshtml", template);

        await _email.SendEmail("Email Verification - ZWine", emailHtml, user.Email.Value);
    }

    public async Task<Result> SendPasswordResetEmailAsync(User user, string token)
    {
        /* Stops sending for LOCKOUT_MINUTES after PASS_RESET_BURST_COUNT emails to prevent
         * malicious spamming of users emails */
        if (!user.EmailCountInfo.CanSendPasswordReset(PASS_RESET_BURST_COUNT, LOCKOUT_MINUTES))
            return Result.Failure(Errors.Invalid("Can't send email now. Try again later"));
        user.EmailCountInfo.IncrementPasswordResetEmails();
        if (user.EmailCountInfo.WarningEmailCount >= PASS_RESET_BURST_COUNT) 
            user.EmailCountInfo.SetPasswordResetEmailTime();
        _db.Users.Update(user);
        await _db.SaveChangesAsync();


        // URL-Encode the parameters so special characters (+, /, =, @) don't break the link
        var encodedEmail = Uri.EscapeDataString(user.Email.Value);
        var encodedToken = Uri.EscapeDataString(token);
        var verificationLink = $"{_config["App:FrontendUrl"]}/reset-password?email={encodedEmail}&token={encodedToken}";

        var template = new ChangePasswordModel(
            verificationLink,
            user.FirstName
        );
        
        string emailHtml = await _template.GenerateEmailAsync("Auth/PasswordReset.cshtml", template);

        await _email.SendEmail("Password Reset Request - ZWine", emailHtml, user.Email.Value);
        return Result.Success();
    }

    public async Task SendSafetyWarningAsync(User user, string message)
    {
        /* Stops sending for LOCKOUT_MINUTES after WARNING_BURST_COUNT emails to prevent
         * malicious spamming of users emails */
        if (!user.EmailCountInfo.CanSendWarning(WARNING_BURST_COUNT, LOCKOUT_MINUTES))
            return;
        user.EmailCountInfo.IncrementWarningEmails();
        if (user.EmailCountInfo.WarningEmailCount >= WARNING_BURST_COUNT) 
            user.EmailCountInfo.SetWarningEmailTime();
        _db.Users.Update(user);
        await _db.SaveChangesAsync();

        var template = new SecurityWarningModel(
            user.FirstName,
            message,
            DateTime.Now
        );
        string emailHtml = await _template.GenerateEmailAsync("Auth/SecurityWarning.cshtml", template);

        await _email.SendEmail("Account Security Warning - ZWine", emailHtml, user.Email.Value);
    }
}