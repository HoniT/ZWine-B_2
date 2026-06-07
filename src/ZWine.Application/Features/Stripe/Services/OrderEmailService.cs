
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.SMTP;
using ZWine.Domain.Emails;
using ZWine.Domain.Entities.Orders;
using ZWine.Domain.Entities.Users;
using ZWine.Domain.Enums.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Features.Stripe.Services;

public class OrderEmailService : IOrderEmailService
{
    private readonly IEmailService _email;
    private readonly IEmailTemplateService _template;
    private readonly IDataContext _db;
    private readonly IConfiguration _config;
    public OrderEmailService(IEmailService email, IEmailTemplateService template, IDataContext db, IConfiguration config)
    {
        _email = email;
        _template = template;
        _db = db;
        _config = config;
    }

    public async Task SendOrderNotificationAsync(List<StuckOrderDto> orders)
    {
        if(orders is null || !orders.Any()) return;

        var adminEmails = await _db.Users
            .Where(u => u.Role == UserRole.Admin)
            .Select(u => u.Email)
            .ToListAsync();

        var template = new StuckOrdersSummaryEmailModel(
            1,
            orders,
            $"{_config["App:FrontendUrl"]}/admin/orders"
        );
        
        string emailHtml = await _template.GenerateEmailAsync("Orders/StuckOrderSummary.cshtml", template);

        foreach(Email email in adminEmails)
            await _email.SendEmail("Orders Pending Processing - ZWine", emailHtml, email.Value);
    }

    public async Task SendReceiptEmailAsync(User user, Order order)
    {
        var template = new OrderReceiptModel(user.FirstName, 
            order.Id.ToString(), order.TotalAmount, 
            order.ShippingAmount, order.TotalAmount + order.ShippingAmount, 
            order.Items.Select(i => new OrderItemModel(i.Quantity, i.WineName, i.TotalPrice)).ToList());
        
        string emailHtml = await _template.GenerateEmailAsync("Orders/OrderReceipt.cshtml", template);

        await _email.SendEmail("Order Receipt - ZWine", emailHtml, user.Email.Value);
    }
}