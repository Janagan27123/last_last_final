using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Infrastructure.Services;

public class SmsService : ISmsService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmsService> _logger;

    public SmsService(IConfiguration configuration, ILogger<SmsService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendSMSAsync(string phoneNumber, string message)
    {
        // TODO: Integrate with actual SMS provider (Twilio, etc.)
        // This is a placeholder implementation
        _logger.LogInformation($"SMS would be sent to {phoneNumber} with message: {message}");
        
        // Example integration with Twilio or other SMS provider would go here
        // For now, we'll just log it
        await Task.CompletedTask;
    }
}


