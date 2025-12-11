using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.Interfaces;

public interface IOTPService
{
    Task<string> GenerateOTPAsync(Guid userId, string contactInfo, OTPType type);
    Task<bool> VerifyOTPAsync(Guid userId, string otpCode, OTPType type);
    Task<bool> IsOTPValidAsync(Guid userId, string otpCode, OTPType type);
}


