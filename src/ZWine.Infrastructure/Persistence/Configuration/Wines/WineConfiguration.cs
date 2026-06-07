
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Infrastructure.Persistence.Configuration.Wines;

public class WineConfiguration : IEntityTypeConfiguration<Wine>
{
    public void Configure(EntityTypeBuilder<Wine> builder)
    {
        builder.Property(w => w.Price)
            .HasPrecision(7, 2);

        builder.Property(w => w.AlcoholPercentage)
            .HasPrecision(5, 2);

        builder
            .HasMany(w => w.GrapeVarieties)
            .WithMany(g => g.Wines)
            .UsingEntity(j => j.ToTable("WineGrapes"));
    }
}