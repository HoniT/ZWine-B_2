
using RazorLight;
using ZWine.Application.Interfaces.SMTP;

namespace ZWine.Infrastructure.SMTP;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly RazorLightEngine _razorEngine;
    public EmailTemplateService()
    {
        _razorEngine = new RazorLightEngineBuilder()
            .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "Emails"))
            .UseMemoryCachingProvider()
            .Build();
    }

    public async Task<string> GenerateEmailAsync<T>(string templateName, T model)
    {
        return await _razorEngine.CompileRenderAsync(templateName, model);
    }
}