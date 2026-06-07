using FluentValidation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;
using Stripe;
using ZWine.Api.Extensions.Auth;
using ZWine.Api.Filters;
using ZWine.Application;
using ZWine.Application.Behaviors;
using ZWine.Application.Features.Auth.Commands.Register;
using ZWine.Infrastructure;
using ZWine.Infrastructure.Workers;

namespace ZWine.Api.Extensions.Core;
public static class ServiceExtensions
{
    public static void UseServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
                cfg.LicenseKey = config["MediatR:LicenseKey"];
            });

        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter("AuthLimiter", opt =>
            {
                opt.Window = TimeSpan.FromMinutes(5);
                opt.PermitLimit = 5;
                opt.QueueLimit = 0;
            });
        });

        services.AddCors(options =>
        {
            options.AddPolicy(name: "ZWine",
                policy  => policy.WithOrigins(config["App:FrontendUrl"]!)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                );
        });

        StripeConfiguration.ApiKey = config.GetSection("Stripe")["SecretKey"];
        
        services.AddInfrastructure(config);
        services.AddApplication();

        services.AddHttpContextAccessor();
        services.AddJwtAuth(config);

        services.AddEndpointsApiExplorer();
        services.AddControllers(c => c.Filters.Add<ResultFilter>()); 
        services.AddValidatorsFromAssembly(typeof(RegisterCommand).Assembly);
        services.AddSwaggerGen(options => {
            options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = []
            });
        });

    }
}
