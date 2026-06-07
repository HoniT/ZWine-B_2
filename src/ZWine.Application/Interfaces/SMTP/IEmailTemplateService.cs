
namespace ZWine.Application.Interfaces.SMTP;
public interface IEmailTemplateService
{
    Task<string> GenerateEmailAsync<T>(string templateName, T model);
}