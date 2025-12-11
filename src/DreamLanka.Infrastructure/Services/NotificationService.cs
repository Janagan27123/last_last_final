using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Enums;
using DreamLanka.Infrastructure.Data;

namespace DreamLanka.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;

    public NotificationService(ApplicationDbContext context, IEmailService emailService, ISmsService smsService)
    {
        _context = context;
        _emailService = emailService;
        _smsService = smsService;
    }

    public async Task SendNotificationAsync(Guid userId, NotificationType type, string title, string message, string? relatedEntityId = null)
    {
        var notification = new Domain.Entities.Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Message = message,
            RelatedEntityId = relatedEntityId,
            IsRead = false
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        await _emailService.SendEmailAsync(to, subject, body);
    }

    public async Task SendSMSAsync(string phoneNumber, string message)
    {
        await _smsService.SendSMSAsync(phoneNumber, message);
    }
}

