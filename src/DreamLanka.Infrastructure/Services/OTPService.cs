using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Enums;
using DreamLanka.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DreamLanka.Infrastructure.Services;

public class OTPService : IOTPService
{
    private readonly ApplicationDbContext _context;
    private readonly Random _random = new();

    public OTPService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateOTPAsync(Guid userId, string contactInfo, OTPType type)
    {
        // Invalidate previous OTPs
        var previousOTPs = await _context.OTPRequests
            .Where(o => o.UserId == userId && o.Type == type && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

        foreach (var otp in previousOTPs)
        {
            otp.IsUsed = true;
            otp.UsedAt = DateTime.UtcNow;
        }

        // Generate new OTP
        var otpCode = _random.Next(100000, 999999).ToString();
        var otpRequest = new Domain.Entities.OTPRequest
        {
            UserId = userId,
            OTPCode = otpCode,
            Type = type,
            ContactInfo = contactInfo,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10), // OTP expires in 10 minutes
            IsUsed = false
        };

        _context.OTPRequests.Add(otpRequest);
        await _context.SaveChangesAsync();

        return otpCode;
    }

    public async Task<bool> VerifyOTPAsync(Guid userId, string otpCode, OTPType type)
    {
        var otpRequest = await _context.OTPRequests
            .Where(o => o.UserId == userId && 
                       o.OTPCode == otpCode && 
                       o.Type == type && 
                       !o.IsUsed && 
                       o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otpRequest == null)
            return false;

        otpRequest.IsUsed = true;
        otpRequest.UsedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> IsOTPValidAsync(Guid userId, string otpCode, OTPType type)
    {
        return await _context.OTPRequests
            .AnyAsync(o => o.UserId == userId && 
                          o.OTPCode == otpCode && 
                          o.Type == type && 
                          !o.IsUsed && 
                          o.ExpiresAt > DateTime.UtcNow);
    }
}


