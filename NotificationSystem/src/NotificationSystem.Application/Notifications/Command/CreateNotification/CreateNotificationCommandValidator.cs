using FluentValidation;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Command.CreateNotification;

public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(command => command.Channel)
            .Must(channel => NotificationRules.TryParseChannel(channel, out _))
            .WithMessage(Errors.Notification.UnknownChannel.Description);

        RuleFor(command => command.Recipient)
            .Custom((recipient, context) =>
            {
                if (NotificationRules.TryParseChannel(context.InstanceToValidate.Channel, out var channel)
                    && !NotificationRules.IsValidRecipient(channel, recipient))
                {
                    context.AddFailure(Errors.Notification.InvalidRecipient(channel).Description);
                }
            });

        RuleFor(command => command.Content)
            .Must(NotificationRules.HasValidContent)
            .WithMessage(Errors.Notification.InvalidContent.Description);

        RuleFor(command => command.TimeZone)
            .Must(timeZone => NotificationRules.TryFindTimeZone(timeZone, out _))
            .WithMessage(Errors.Notification.UnknownTimeZone.Description);

        RuleFor(command => command.Priority)
            .Must(priority => NotificationRules.TryParsePriority(priority, out _))
            .WithMessage(Errors.Notification.UnknownPriority.Description);

        RuleFor(command => command.ScheduledAt)
            .Must(NotificationRules.IsLocalTime)
            .WithMessage(Errors.Notification.ScheduledAtWithOffset.Description)
            .Custom((scheduledAt, context) =>
            {
                if (NotificationRules.IsLocalTime(scheduledAt)
                    && NotificationRules.TryFindTimeZone(context.InstanceToValidate.TimeZone, out var timeZone)
                    && !NotificationRules.TryConvertToUtc(scheduledAt, timeZone, out _))
                {
                    context.AddFailure(Errors.Notification.ScheduledAtDoesNotExist.Description);
                }
            });
    }
}
