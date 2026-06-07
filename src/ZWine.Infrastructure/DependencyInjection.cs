using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZWine.Application.Interfaces.Maps;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Security;
using ZWine.Application.Interfaces.SMTP;
using ZWine.Application.Interfaces.Storage;
using ZWine.Infrastructure.Maps;
using ZWine.Infrastructure.Persistence;
using ZWine.Infrastructure.Security;
using ZWine.Infrastructure.SMTP;
using ZWine.Infrastructure.Storage;
using ZWine.Infrastructure.Workers;

namespace ZWine.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // Data context
        services.AddDbContext<DataContext>((sp, opt) => opt.UseSqlServer(config.GetConnectionString("DefaultConnection")));
        services.AddScoped<IDataContext>(sp => sp.GetRequiredService<DataContext>());

        // JWT
        services.AddSingleton(config);
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<ICookieService, CookieService>();
        var jwt = config.GetSection("Jwt").Get<JwtSettings>();
        services.AddSingleton(jwt!);

        // SMTP
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IEmailTemplateService, EmailTemplateService>();

        // Storage
        services.AddScoped<IStaticUploadService, StaticUploadService>();

        // Maps
        services.AddHttpClient<IMapsService, MapsService>();

        services.AddHostedService<StuckOrderNotifierWorker>();

        return services;
    }
}