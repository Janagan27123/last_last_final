using AutoMapper;
using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Admin;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Application.Services;

public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IQueryService _queryService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<AdminService> _logger;

    public AdminService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IQueryService queryService,
        INotificationService notificationService,
        ILogger<AdminService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _queryService = queryService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<ServiceResponse> ReviewKYCAsync(Guid adminId, KYCReviewDto dto)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            var kycDetails = await _unitOfWork.KYCDetails.FindAsync(k => k.UserId == dto.UserId);
            var kyc = kycDetails.FirstOrDefault();

            if (kyc == null)
            {
                return ServiceResponse.FailureResult("KYC details not found");
            }

            if (dto.IsApproved)
            {
                user.Status = UserStatus.Active;
                kyc.ReviewedAt = DateTime.UtcNow;
                kyc.ReviewedBy = adminId;
                kyc.AdminNotes = dto.AdminNotes;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.KYCDetails.UpdateAsync(kyc);

                await _notificationService.SendNotificationAsync(user.Id, NotificationType.KYCApproved,
                    "KYC Approved", "Your KYC verification has been approved. Your account is now active.");
            }
            else
            {
                user.Status = UserStatus.Rejected;
                kyc.ReviewedAt = DateTime.UtcNow;
                kyc.ReviewedBy = adminId;
                kyc.AdminNotes = dto.AdminNotes;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.KYCDetails.UpdateAsync(kyc);

                await _notificationService.SendNotificationAsync(user.Id, NotificationType.KYCRejected,
                    "KYC Rejected", $"Your KYC verification has been rejected. Reason: {dto.AdminNotes ?? "Please contact support"}");
            }

            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult($"KYC {(dto.IsApproved ? "approved" : "rejected")} successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reviewing KYC");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<List<UserDto>>> GetPendingKYCUsersAsync()
    {
        try
        {
            var users = await _queryService.GetPendingKYCUsersWithDetailsAsync();
            var userDtos = users.Select(u => _mapper.Map<UserDto>(u)).ToList();
            return ServiceResponse<List<UserDto>>.SuccessResult(userDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending KYC users");
            return ServiceResponse<List<UserDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<DashboardStatsDto>> GetDashboardStatsAsync()
    {
        try
        {
            var stats = await _queryService.GetDashboardStatsAsync();
            return ServiceResponse<DashboardStatsDto>.SuccessResult(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting dashboard stats");
            return ServiceResponse<DashboardStatsDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<List<UserDto>>> GetAllUsersAsync()
    {
        try
        {
            var users = await _queryService.GetAllUsersWithDetailsAsync();
            var userDtos = users.Select(u => _mapper.Map<UserDto>(u)).ToList();
            return ServiceResponse<List<UserDto>>.SuccessResult(userDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            return ServiceResponse<List<UserDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> SuspendUserAsync(Guid userId, string reason)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            user.Status = UserStatus.Suspended;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendNotificationAsync(userId, NotificationType.General,
                "Account Suspended", $"Your account has been suspended. Reason: {reason}");

            return ServiceResponse.SuccessResult("User suspended successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error suspending user");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> ActivateUserAsync(Guid userId)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            user.Status = UserStatus.Active;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("User activated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error activating user");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }
}

