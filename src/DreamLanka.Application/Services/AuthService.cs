using AutoMapper;
using BCrypt.Net;
using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Auth;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using DreamLanka.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly IOTPService _otpService;
    private readonly INotificationService _notificationService;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        IOTPService otpService,
        INotificationService notificationService,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _otpService = otpService;
        _notificationService = notificationService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        try
        {
            // Check if user already exists
            var existingUser = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email || u.PhoneNumber == request.PhoneNumber);
            if (existingUser.Any())
            {
                return ServiceResponse<RegisterResponseDto>.FailureResult("User with this email or phone number already exists");
            }

            // Create new user
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role,
                Status = UserStatus.PendingKYC,
                IsEmailVerified = false,
                IsPhoneVerified = false
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Create role mapping
            var roleMapping = new UserRoleMapping
            {
                UserId = user.Id,
                Role = request.Role
            };
            await _unitOfWork.UserRoleMappings.AddAsync(roleMapping);

            // Generate and send OTP
            var otpCode = await _otpService.GenerateOTPAsync(user.Id, user.Email, OTPType.Email);
            await _notificationService.SendEmailAsync(user.Email, "Verify Your Email", $"Your OTP code is: {otpCode}");

            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse<RegisterResponseDto>.SuccessResult(
                new RegisterResponseDto
                {
                    UserId = user.Id,
                    Email = user.Email,
                    Message = "Registration successful. Please verify your email with the OTP sent to your email."
                },
                "Registration successful"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return ServiceResponse<RegisterResponseDto>.FailureResult("An error occurred during registration");
        }
    }

    public async Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        try
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            var user = users.FirstOrDefault();

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return ServiceResponse<LoginResponseDto>.FailureResult("Invalid email or password");
            }

            if (user.Status == UserStatus.PendingKYC || user.Status == UserStatus.WaitingForAdminApproval)
            {
                return ServiceResponse<LoginResponseDto>.FailureResult("Your account is pending verification. Please complete KYC verification.");
            }

            if (user.Status == UserStatus.Rejected || user.Status == UserStatus.Suspended)
            {
                return ServiceResponse<LoginResponseDto>.FailureResult("Your account has been suspended or rejected. Please contact support.");
            }

            var token = _jwtService.GenerateToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);

            return ServiceResponse<LoginResponseDto>.SuccessResult(
                new LoginResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    TokenExpiry = DateTime.UtcNow.AddMinutes(60),
                    User = userDto
                },
                "Login successful"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return ServiceResponse<LoginResponseDto>.FailureResult("An error occurred during login");
        }
    }

    public async Task<ServiceResponse<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        try
        {
            var userId = _jwtService.ValidateToken(request.Token);
            if (userId == null)
            {
                return ServiceResponse<LoginResponseDto>.FailureResult("Invalid token");
            }

            var users = await _unitOfWork.Users.FindAsync(u => u.Id == userId && u.RefreshToken == request.RefreshToken);
            var user = users.FirstOrDefault();

            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return ServiceResponse<LoginResponseDto>.FailureResult("Invalid refresh token");
            }

            var newToken = _jwtService.GenerateToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);

            return ServiceResponse<LoginResponseDto>.SuccessResult(
                new LoginResponseDto
                {
                    Token = newToken,
                    RefreshToken = newRefreshToken,
                    TokenExpiry = DateTime.UtcNow.AddMinutes(60),
                    User = userDto
                },
                "Token refreshed successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return ServiceResponse<LoginResponseDto>.FailureResult("An error occurred during token refresh");
        }
    }

    public async Task<ServiceResponse> VerifyOTPAsync(VerifyOTPRequestDto request)
    {
        try
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            var isValid = await _otpService.VerifyOTPAsync(user.Id, request.OTPCode, request.Type);
            if (!isValid)
            {
                return ServiceResponse.FailureResult("Invalid or expired OTP");
            }

            if (request.Type == OTPType.Email)
            {
                user.IsEmailVerified = true;
            }
            else if (request.Type == OTPType.SMS)
            {
                user.IsPhoneVerified = true;
            }

            // If KYC is uploaded, move to waiting for admin approval
            var kycDetail = await _unitOfWork.KYCDetails.FindAsync(k => k.UserId == user.Id);
            if (kycDetail.Any() && user.Status == UserStatus.PendingKYC)
            {
                user.Status = UserStatus.WaitingForAdminApproval;
            }

            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("OTP verified successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OTP verification");
            return ServiceResponse.FailureResult("An error occurred during OTP verification");
        }
    }

    public async Task<ServiceResponse> ResendOTPAsync(ResendOTPRequestDto request)
    {
        try
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            var otpCode = await _otpService.GenerateOTPAsync(user.Id, user.Email, request.Type);

            if (request.Type == OTPType.Email)
            {
                await _notificationService.SendEmailAsync(user.Email, "Your OTP Code", $"Your OTP code is: {otpCode}");
            }
            else if (request.Type == OTPType.SMS)
            {
                await _notificationService.SendSMSAsync(user.PhoneNumber, $"Your OTP code is: {otpCode}");
            }

            return ServiceResponse.SuccessResult("OTP sent successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OTP resend");
            return ServiceResponse.FailureResult("An error occurred while sending OTP");
        }
    }

    public async Task<ServiceResponse> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        try
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                // Don't reveal if user exists for security
                return ServiceResponse.SuccessResult("If the email exists, an OTP has been sent");
            }

            var otpCode = await _otpService.GenerateOTPAsync(user.Id, user.Email, OTPType.Email);
            await _notificationService.SendEmailAsync(user.Email, "Password Reset OTP", $"Your password reset OTP is: {otpCode}");

            return ServiceResponse.SuccessResult("If the email exists, an OTP has been sent");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during forgot password");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        try
        {
            var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
            var user = users.FirstOrDefault();

            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            var isValid = await _otpService.VerifyOTPAsync(user.Id, request.OTPCode, OTPType.Email);
            if (!isValid)
            {
                return ServiceResponse.FailureResult("Invalid or expired OTP");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Password reset successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset");
            return ServiceResponse.FailureResult("An error occurred during password reset");
        }
    }
}

