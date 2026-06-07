
using Microsoft.EntityFrameworkCore;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.Entities.Carts;
using ZWine.Domain.Entities.Config;
using ZWine.Domain.Entities.Orders;
using ZWine.Domain.Entities.Users;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Interfaces.Persistence;
public interface IDataContext
{
    DbSet<User> Users { get; }
    DbSet<EmailVerification> EmailVerifications { get; }
    DbSet<ShippingAddress> ShippingAddresses { get; }

    DbSet<Cart> Carts { get; }
    DbSet<CartItem> CartItems { get; }

    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }


    DbSet<Region> Regions { get; }
    DbSet<Grape> Grapes { get; }
    DbSet<Wine> Wines { get; }

    DbSet<SiteConfig> SiteConfigs { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}