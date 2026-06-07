using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZWine.Domain.Entities.Users;

namespace ZWine.Infrastructure.Persistence.Configuration.Users;

public class ShippingAddressConfiguration : IEntityTypeConfiguration<ShippingAddress>
{
    public void Configure(EntityTypeBuilder<ShippingAddress> builder)
    {
        builder.HasKey(sa => sa.Id);

        // This is the part that fixes your error
        builder.OwnsOne(sa => sa.PhoneNumber, pn =>
        {
            pn.Property(p => p.Value)
              .HasColumnName("PhoneNumber")
              .IsRequired();
        });
    }
}