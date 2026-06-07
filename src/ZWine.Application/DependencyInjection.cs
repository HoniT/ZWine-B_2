
using Microsoft.Extensions.DependencyInjection;
using ZWine.Application.Features.Auth.Services;
using ZWine.Application.Features.Orders.Services;
using ZWine.Application.Features.Stripe.Services;

namespace ZWine.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthEmailService, AuthEmailService>();
        services.AddScoped<IShippingService, ShippingService>();
        services.AddScoped<IOrderEmailService, OrderEmailService>();

        return services;
    }
}