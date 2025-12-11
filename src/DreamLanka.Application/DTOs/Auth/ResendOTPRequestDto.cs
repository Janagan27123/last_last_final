using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.DTOs.Auth;

public class ResendOTPRequestDto
{
    public string Email { get; set; } = string.Empty;
    public OTPType Type { get; set; }
}


