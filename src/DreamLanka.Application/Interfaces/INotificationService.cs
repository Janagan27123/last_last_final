using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.Interfaces;

public interface INotificationService
{
    Task SendNotificationAsync(Guid userId, NotificationType type, string title, string message, string? relatedEntityId = null);
    Task SendEmailAsync(string to, string subject, string body);
    Task SendSMSAsync(string phoneNumber, string message);
}


