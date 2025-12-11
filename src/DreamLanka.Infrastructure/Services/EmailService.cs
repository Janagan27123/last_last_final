using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        // TODO: Integrate with actual email provider (SendGrid, SMTP, etc.)
        // This is a placeholder implementation
        _logger.LogInformation($"Email would be sent to {to} with subject: {subject}");
        
        // Example integration with SendGrid or SMTP would go here
        // For now, we'll just log it
        await Task.CompletedTask;
    }
}


