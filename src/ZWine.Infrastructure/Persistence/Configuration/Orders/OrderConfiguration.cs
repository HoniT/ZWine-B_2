using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZWine.Domain.Entities.Orders;

namespace ZWine.Infrastructure.Persistence.Configuration.Orders;
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.OwnsOne(o => o.ShippingAddress);

        builder.HasMany(o => o.Items)
               .WithOne()
               .HasForeignKey("OrderId") // Shadow property
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(o => o.ShippingAmount)
            .HasPrecision(6, 2);

        builder.Navigation(o => o.Items)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}