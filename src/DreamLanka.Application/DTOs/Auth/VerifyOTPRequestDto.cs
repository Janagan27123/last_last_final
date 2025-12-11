using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.DTOs.Auth;

public class VerifyOTPRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string OTPCode { get; set; } = string.Empty;
    public OTPType Type { get; set; }
}


