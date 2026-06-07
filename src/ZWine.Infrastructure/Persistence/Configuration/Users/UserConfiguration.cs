using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZWine.Domain.Entities.Users;
using ZWine.Domain.ValueObjects;

namespace ZWine.Infrastructure.Persistence.Configuration.Users;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(x => x.Email)
            .HasConversion(
                email => email.Value, // Converting to raw value
                value => Email.Create(value).Value!
            )
            .HasMaxLength(255)
            .IsRequired(); // Ensures the DB column is NOT NULL

        builder.Property(x => x.PhoneNumber)
            .HasConversion(
                phoneNumber => phoneNumber.Value, // Converting to raw value
                value => PhoneNumber.Create(value).Value!
            )
            .HasMaxLength(255)
            .IsRequired(); // Ensures the DB column is NOT NULL

        builder.HasIndex(x => x.Email)
            .IsUnique();

        builder.HasIndex(x => x.Role);

        builder.OwnsOne(x => x.EmailCountInfo);
    }
}