using MediatR;
using Microsoft.Extensions.Configuration;
using ZWine.Domain.Common.Results;
using StripeCore = Stripe;
using StripeCheckout = Stripe.Checkout;
using ZWine.Application.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Features.Stripe.Services;

namespace ZWine.Application.Features.Stripe.Commands.HandleStripeWebhook;

public class HandleStripeWebhookHandler : IRequestHandler<HandleStripeWebhookCommand, Result>
{
    private readonly string _webhookSecret;
    private readonly IDataContext _db;
    private readonly IOrderEmailService _email;
    public HandleStripeWebhookHandler(IDataContext db, IConfiguration config, IOrderEmailService email)
    {
        _db = db;
        _webhookSecret = config["Stripe:WebhookSecret"]!;
        _email = email;
    }

    public async Task<Result> Handle(HandleStripeWebhookCommand request, CancellationToken ct)
    {
        try
        {
            var stripeEvent = StripeCore.EventUtility.ConstructEvent(
                request.Json,
                request.Signature,
                _webhookSecret,
                throwOnApiVersionMismatch: false 
            );

            if (stripeEvent.Type == StripeCore.EventTypes.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as StripeCheckout.Session;

                if (session!.Metadata.TryGetValue("OrderId", out var orderIdStr) && 
                    int.TryParse(orderIdStr, out var orderId) &&
                    session.Metadata.TryGetValue("UserId", out var userIdStr) &&
                    int.TryParse(userIdStr, out var userId))
                {
                    var order = await _db.Orders
                        .Include(o => o.Items)
                        .FirstOrDefaultAsync(o => o.Id == orderId, ct);
                    var user = await _db.Users
                        .Include(u => u.Cart)
                            .ThenInclude(c => c.CartItems)
                                .ThenInclude(i => i.Wine)
                        .FirstOrDefaultAsync(u => u.Id == userId, ct);
                    if (order is not null && user is not null)
                    {
                        order.ConfirmPayment(); 
                        
                        var cart = user.Cart;

                        if (cart is not null && cart.CartItems.Any()) {
                            // Updating wine stocks
                            cart.CartItems.ForEach(i => i.Wine.UpdateStock(-i.Quantity));

                            _db.CartItems.RemoveRange(cart.CartItems);
                        }

                        await _db.SaveChangesAsync(ct);

                        await _email.SendReceiptEmailAsync(user, order);
                        await _email.SendOrderNotificationAsync(new(){new(order.Id, order.OrderDate, user.Email.Value, order.TotalAmount + order.ShippingAmount)});

                        Console.WriteLine($"Successfully processed order {orderId}");
                    }
                }
            }

            return Result.Success(); 
        }
        catch (StripeCore.StripeException)
        {
            return Result.Failure(Errors.Invalid("Invalid Stripe Signature")); 
        }
    }
}