
using ZWine.Api.Extensions.Auth;
using ZWine.Api.Middleware;

namespace ZWine.Api.Extensions.Core;

public static class ApplicationExtensions
{
    public static WebApplication UseApplication(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseStaticFiles();

        app.UseCors("ZWine"); 

        app.UseRateLimiter();

        app.UseValidationProblemDetails();

        app.UseHttpsRedirection();

        app.UseJwtAuth();

        app.MapControllers();

        return app;
    }
}
