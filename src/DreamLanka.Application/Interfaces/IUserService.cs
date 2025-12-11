using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.User;

namespace DreamLanka.Application.Interfaces;

public interface IUserService
{
    Task<ServiceResponse<UserDto>> GetProfileAsync(Guid userId);
    Task<ServiceResponse<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    Task<ServiceResponse> UploadKYCAsync(Guid userId, KYCUploadDto dto);
    Task<ServiceResponse<BankDetailDto>> AddBankDetailsAsync(Guid userId, BankDetailDto dto);
    Task<ServiceResponse<BankDetailDto>> GetBankDetailsAsync(Guid userId);
    Task<ServiceResponse> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
}


