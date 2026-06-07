
using ZWine.Domain.Emails;
using ZWine.Domain.Entities.Orders;
using ZWine.Domain.Entities.Users;

namespace ZWine.Application.Features.Stripe.Services;
public interface IOrderEmailService
{
    Task SendReceiptEmailAsync(User user, Order order);
    Task SendOrderNotificationAsync(List<StuckOrderDto> orders);
}