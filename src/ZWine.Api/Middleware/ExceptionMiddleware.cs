using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Microsoft.IdentityModel.Tokens;

namespace ZWine.Api.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (ValidationException ex)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            ctx.Response.ContentType = "application/problem+json";

            var errors = ex.Errors
                .GroupBy(e => string.IsNullOrWhiteSpace(e.PropertyName) ? "General" : e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            ValidationProblemDetails details = new ValidationProblemDetails()
            {
                Errors = errors,
                Detail = ex.Message,
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest
            };

            await ctx.Response.WriteAsJsonAsync(details);
        }
        catch (Exception ex) when(
            ex is SecurityTokenMalformedException
            || ex is SecurityTokenExpiredException
            || ex is SecurityTokenInvalidSignatureException
        )
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/json";

            await ctx.Response.WriteAsJsonAsync(new
            {
                error = "authentication_failed",
                message = "Invalid Token Error"
            });
        }
    }
}

public static class ExceptionExtensions
{
    public static IApplicationBuilder UseValidationProblemDetails(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionMiddleware>();
}