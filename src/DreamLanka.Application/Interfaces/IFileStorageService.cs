using Microsoft.AspNetCore.Http;

namespace DreamLanka.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(IFormFile file, string folderPath);
    Task<bool> DeleteFileAsync(string filePath);
    Task<string> UploadImageAsync(IFormFile file, string folderPath);
}

