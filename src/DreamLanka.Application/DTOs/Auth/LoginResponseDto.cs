using DreamLanka.Application.DTOs.User;

namespace DreamLanka.Application.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpiry { get; set; }
    public UserDto User { get; set; } = null!;
}

