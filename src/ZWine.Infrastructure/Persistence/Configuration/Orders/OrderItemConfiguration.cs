using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZWine.Domain.Entities.Orders;

namespace ZWine.Infrastructure.Persistence.Configuration.Orders;
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(w => w.UnitPrice)
            .HasPrecision(7, 2);
    }
}