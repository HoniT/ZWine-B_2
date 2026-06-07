
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Entities.Config;

namespace ZWine.Infrastructure.Persistence.Configuration.SiteConfigs;

public class SiteConfigConfigurations : IEntityTypeConfiguration<SiteConfig>
{
    public void Configure(EntityTypeBuilder<SiteConfig> builder)
    {
        builder.HasData(new SiteConfig
        {
            Id = 1,
            CreatedAt = DateTime.MinValue,
            GelPerKilometer = 1,
            MaxShippingCost = 50
        });
        builder.Property(x => x.GelPerKilometer)
            .HasPrecision(5, 2);
        builder.Property(x => x.MaxShippingCost)
            .HasPrecision(5, 2);
    }
}