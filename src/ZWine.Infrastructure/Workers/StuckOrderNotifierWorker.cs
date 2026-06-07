using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ZWine.Application.Features.Stripe.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Emails;
using ZWine.Domain.Enums.Orders;

namespace ZWine.Infrastructure.Workers;

public class StuckOrderNotifierWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public StuckOrderNotifierWorker(IServiceProvider serviceProvider) 
    {
        _serviceProvider = serviceProvider;
    }

    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("ZWine Stuck Order Notifier is starting.");

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(30));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await CheckForStuckOrdersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex + "An error occurred while checking for stuck orders.");
            }
        }
    }

    private async Task CheckForStuckOrdersAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        
        var db = scope.ServiceProvider.GetRequiredService<IDataContext>();
        var email = scope.ServiceProvider.GetRequiredService<IOrderEmailService>();

        var stuckOrders = await db.Orders
            .Where(o => o.Status == OrderStatus.Paid && o.OrderDate < DateTime.UtcNow.AddMinutes(-30))
            .Select(o => new StuckOrderDto(o.Id, o.OrderDate, null, o.TotalAmount + o.ShippingAmount))
            .ToListAsync(ct);
            
        if(stuckOrders.Any()) 
        {
            await email.SendOrderNotificationAsync(stuckOrders);
        }
    }
}