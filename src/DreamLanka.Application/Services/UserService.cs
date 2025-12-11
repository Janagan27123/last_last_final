using AutoMapper;
using BCrypt.Net;
using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ServiceResponse<UserDto>> GetProfileAsync(Guid userId)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse<UserDto>.FailureResult("User not found");
            }

            var userDto = _mapper.Map<UserDto>(user);
            return ServiceResponse<UserDto>.SuccessResult(userDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user profile");
            return ServiceResponse<UserDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse<UserDto>.FailureResult("User not found");
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNumber = dto.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            return ServiceResponse<UserDto>.SuccessResult(userDto, "Profile updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user profile");
            return ServiceResponse<UserDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> UploadKYCAsync(Guid userId, KYCUploadDto dto)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            // Upload KYC documents
            var nicFrontUrl = await _fileStorageService.UploadImageAsync(dto.NICFrontPhoto, "kyc");
            var nicBackUrl = await _fileStorageService.UploadImageAsync(dto.NICBackPhoto, "kyc");
            var selfieUrl = await _fileStorageService.UploadImageAsync(dto.SelfiePhoto, "kyc");
            var addressProofUrl = await _fileStorageService.UploadFileAsync(dto.AddressProof, "kyc");

            // Check if KYC already exists
            var existingKYC = await _unitOfWork.KYCDetails.FindAsync(k => k.UserId == userId);
            var kycDetail = existingKYC.FirstOrDefault();

            if (kycDetail == null)
            {
                kycDetail = new KYCDetail
                {
                    UserId = userId,
                    NICFrontPhotoUrl = nicFrontUrl,
                    NICBackPhotoUrl = nicBackUrl,
                    SelfiePhotoUrl = selfieUrl,
                    AddressProofUrl = addressProofUrl
                };
                await _unitOfWork.KYCDetails.AddAsync(kycDetail);
            }
            else
            {
                kycDetail.NICFrontPhotoUrl = nicFrontUrl;
                kycDetail.NICBackPhotoUrl = nicBackUrl;
                kycDetail.SelfiePhotoUrl = selfieUrl;
                kycDetail.AddressProofUrl = addressProofUrl;
                await _unitOfWork.KYCDetails.UpdateAsync(kycDetail);
            }

            // Update user status if OTP is verified
            if (user.IsEmailVerified || user.IsPhoneVerified)
            {
                user.Status = Domain.Enums.UserStatus.WaitingForAdminApproval;
                await _unitOfWork.Users.UpdateAsync(user);
            }

            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("KYC documents uploaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading KYC documents");
            return ServiceResponse.FailureResult("An error occurred while uploading KYC documents");
        }
    }

    public async Task<ServiceResponse<BankDetailDto>> AddBankDetailsAsync(Guid userId, BankDetailDto dto)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse<BankDetailDto>.FailureResult("User not found");
            }

            var existingBankDetails = await _unitOfWork.BankDetails.FindAsync(b => b.UserId == userId);
            var bankDetail = existingBankDetails.FirstOrDefault();

            if (bankDetail == null)
            {
                bankDetail = _mapper.Map<BankDetail>(dto);
                bankDetail.UserId = userId;
                await _unitOfWork.BankDetails.AddAsync(bankDetail);
            }
            else
            {
                _mapper.Map(dto, bankDetail);
                bankDetail.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BankDetails.UpdateAsync(bankDetail);
            }

            await _unitOfWork.SaveChangesAsync();

            var bankDetailDto = _mapper.Map<BankDetailDto>(bankDetail);
            return ServiceResponse<BankDetailDto>.SuccessResult(bankDetailDto, "Bank details saved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving bank details");
            return ServiceResponse<BankDetailDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<BankDetailDto>> GetBankDetailsAsync(Guid userId)
    {
        try
        {
            var bankDetails = await _unitOfWork.BankDetails.FindAsync(b => b.UserId == userId);
            var bankDetail = bankDetails.FirstOrDefault();

            if (bankDetail == null)
            {
                return ServiceResponse<BankDetailDto>.FailureResult("Bank details not found");
            }

            var bankDetailDto = _mapper.Map<BankDetailDto>(bankDetail);
            return ServiceResponse<BankDetailDto>.SuccessResult(bankDetailDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bank details");
            return ServiceResponse<BankDetailDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        try
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                return ServiceResponse.FailureResult("User not found");
            }

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            {
                return ServiceResponse.FailureResult("Current password is incorrect");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Password changed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }
}


