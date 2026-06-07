using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.Entities.Carts;
using ZWine.Domain.Entities.Config;
using ZWine.Domain.Entities.Orders;
using ZWine.Domain.Entities.Users;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Infrastructure.Persistence;
public sealed class DataContext : DbContext, IDataContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<EmailVerification> EmailVerifications => Set<EmailVerification>();
    public DbSet<ShippingAddress> ShippingAddresses => Set<ShippingAddress>();

    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Grape> Grapes => Set<Grape>();
    public DbSet<Wine> Wines => Set<Wine>();

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<SiteConfig> SiteConfigs => Set<SiteConfig>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configs
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
    }
}
