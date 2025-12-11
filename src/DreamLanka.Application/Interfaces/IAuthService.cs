using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Auth;

namespace DreamLanka.Application.Interfaces;

public interface IAuthService
{
    Task<ServiceResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request);
    Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    Task<ServiceResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request);
    Task<ServiceResponse> VerifyOTPAsync(VerifyOTPRequestDto request);
    Task<ServiceResponse> ResendOTPAsync(ResendOTPRequestDto request);
    Task<ServiceResponse> ForgotPasswordAsync(ForgotPasswordRequestDto request);
    Task<ServiceResponse> ResetPasswordAsync(ResetPasswordRequestDto request);
}


