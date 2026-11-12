namespace NotificationSystem.Infrastructure.Delivery;

internal sealed record SmtpSettings(string Host, int Port, string From);
