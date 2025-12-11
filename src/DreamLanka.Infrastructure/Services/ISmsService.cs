namespace DreamLanka.Infrastructure.Services;

public interface ISmsService
{
    Task SendSMSAsync(string phoneNumber, string message);
}


