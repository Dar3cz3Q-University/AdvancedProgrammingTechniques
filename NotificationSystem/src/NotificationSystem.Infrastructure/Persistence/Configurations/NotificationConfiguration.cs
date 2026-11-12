using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Infrastructure.Persistence.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(notification => notification.Id);
        builder.Property(notification => notification.Id)
            .HasConversion(
                id => id.Value,
                value => NotificationId.Create(value))
            .ValueGeneratedNever();

        builder.Property(notification => notification.Recipient)
            .HasMaxLength(NotificationRules.MaxRecipientLength)
            .IsRequired();

        builder.Property(notification => notification.Channel)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(notification => notification.Content)
            .HasMaxLength(NotificationRules.MaxContentLength)
            .IsRequired();

        builder.Property(notification => notification.TimeZoneId)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(notification => notification.Priority)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(notification => notification.ScheduledAt)
            .IsRequired();

        builder.Property(notification => notification.DeliverAt)
            .IsRequired();

        builder.Property(notification => notification.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(notification => notification.Attempts)
            .IsRequired();

        builder.Property(notification => notification.CreatedAt)
            .IsRequired();

        builder.Property(notification => notification.SentAt);

        builder.Property<uint>("Version")
            .IsRowVersion();

        builder.HasIndex(notification => new { notification.Status, notification.DeliverAt });
    }
}
