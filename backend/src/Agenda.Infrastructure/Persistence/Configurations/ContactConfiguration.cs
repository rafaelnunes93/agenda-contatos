using Agenda.Domain.Common;
using Agenda.Domain.Contacts;
using Agenda.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Persistence.Configurations;

internal sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    private const int PhoneMaxLength = 11;

    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts");

        builder.HasKey(contact => contact.Id);
        builder.Property(contact => contact.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(contact => contact.OwnerId).HasColumnName("owner_id");

        builder.Property(contact => contact.Name)
            .HasColumnName("name")
            .HasMaxLength(PersonName.MaxLength)
            .HasConversion(name => name.Value, value => PersonName.Create(value).Value);

        builder.Property(contact => contact.Email)
            .HasColumnName("email")
            .HasMaxLength(Email.MaxLength)
            .HasConversion(email => email.Value, value => Email.Create(value).Value);

        builder.Property(contact => contact.Phone)
            .HasColumnName("phone")
            .HasMaxLength(PhoneMaxLength)
            .HasConversion(phone => phone.Value, value => PhoneNumber.Create(value).Value);

        builder.Property(contact => contact.CreatedAtUtc).HasColumnName("created_at");
        builder.Property(contact => contact.UpdatedAtUtc).HasColumnName("updated_at");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(contact => contact.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(contact => new { contact.OwnerId, contact.Email })
            .IsUnique()
            .HasDatabaseName("ux_contacts_owner_id_email");

        builder.Ignore(contact => contact.DomainEvents);
    }
}
