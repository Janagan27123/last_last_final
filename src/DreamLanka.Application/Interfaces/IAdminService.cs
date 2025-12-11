using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Admin;
using DreamLanka.Application.DTOs.User;

namespace DreamLanka.Application.Interfaces;

public interface IAdminService
{
    Task<ServiceResponse> ReviewKYCAsync(Guid adminId, KYCReviewDto dto);
    Task<ServiceResponse<List<UserDto>>> GetPendingKYCUsersAsync();
    Task<ServiceResponse<DashboardStatsDto>> GetDashboardStatsAsync();
    Task<ServiceResponse<List<UserDto>>> GetAllUsersAsync();
    Task<ServiceResponse> SuspendUserAsync(Guid userId, string reason);
    Task<ServiceResponse> ActivateUserAsync(Guid userId);
}

