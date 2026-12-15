using Agenda.Domain.Common;
using Agenda.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(user => user.Name)
            .HasColumnName("name")
            .HasMaxLength(PersonName.MaxLength)
            .HasConversion(name => name.Value, value => PersonName.Create(value).Value);

        builder.Property(user => user.Email)
            .HasColumnName("email")
            .HasMaxLength(Email.MaxLength)
            .HasConversion(email => email.Value, value => Email.Create(value).Value);

        builder.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(256);
        builder.Property(user => user.CreatedAtUtc).HasColumnName("created_at");

        builder.HasIndex(user => user.Email).IsUnique().HasDatabaseName("ux_users_email");

        builder.Ignore(user => user.DomainEvents);
    }
}
