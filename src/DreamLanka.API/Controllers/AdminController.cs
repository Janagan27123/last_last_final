using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Admin;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DreamLanka.API.Controllers;

/// <summary>
/// Admin endpoints for managing users, KYC approvals, and dashboard analytics
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    private Guid GetAdminId()
    {
        return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    /// <summary>
    /// Get dashboard statistics
    /// </summary>
    [HttpGet("dashboard/stats")]
    [ProducesResponseType(typeof(ServiceResponse<DashboardStatsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<DashboardStatsDto>>> GetDashboardStats()
    {
        var result = await _adminService.GetDashboardStatsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get all pending KYC approvals
    /// </summary>
    [HttpGet("kyc/pending")]
    [ProducesResponseType(typeof(ServiceResponse<List<UserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<UserDto>>>> GetPendingKYC()
    {
        var result = await _adminService.GetPendingKYCUsersAsync();
        return Ok(result);
    }

    /// <summary>
    /// Review and approve/reject KYC
    /// </summary>
    [HttpPost("kyc/review")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> ReviewKYC([FromBody] KYCReviewDto dto)
    {
        var result = await _adminService.ReviewKYCAsync(GetAdminId(), dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(ServiceResponse<List<UserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<UserDto>>>> GetAllUsers()
    {
        var result = await _adminService.GetAllUsersAsync();
        return Ok(result);
    }

    /// <summary>
    /// Suspend a user
    /// </summary>
    [HttpPost("users/{userId}/suspend")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> SuspendUser(Guid userId, [FromBody] SuspendUserDto dto)
    {
        var result = await _adminService.SuspendUserAsync(userId, dto.Reason);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Activate a user
    /// </summary>
    [HttpPost("users/{userId}/activate")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> ActivateUser(Guid userId)
    {
        var result = await _adminService.ActivateUserAsync(userId);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

public class SuspendUserDto
{
    public string Reason { get; set; } = string.Empty;
}

