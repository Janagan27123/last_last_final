using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DreamLanka.API.Controllers;

/// <summary>
/// User profile and KYC management endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    private Guid GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
    }

    /// <summary>
    /// Get current user profile
    /// </summary>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(ServiceResponse<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<UserDto>>> GetProfile()
    {
        var userId = GetUserId();
        var result = await _userService.GetProfileAsync(userId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Update user profile
    /// </summary>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(ServiceResponse<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<UserDto>>> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = GetUserId();
        var result = await _userService.UpdateProfileAsync(userId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Upload KYC documents (NIC front, NIC back, selfie, address proof)
    /// </summary>
    [HttpPost("kyc")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> UploadKYC([FromForm] KYCUploadDto dto)
    {
        var userId = GetUserId();
        var result = await _userService.UploadKYCAsync(userId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Add or update bank details (for vendors and delivery partners)
    /// </summary>
    [HttpPost("bank-details")]
    [ProducesResponseType(typeof(ServiceResponse<BankDetailDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<BankDetailDto>>> AddBankDetails([FromBody] BankDetailDto dto)
    {
        var userId = GetUserId();
        var result = await _userService.AddBankDetailsAsync(userId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get bank details
    /// </summary>
    [HttpGet("bank-details")]
    [ProducesResponseType(typeof(ServiceResponse<BankDetailDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<BankDetailDto>>> GetBankDetails()
    {
        var userId = GetUserId();
        var result = await _userService.GetBankDetailsAsync(userId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Change password
    /// </summary>
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = GetUserId();
        var result = await _userService.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}


