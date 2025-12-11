using Microsoft.AspNetCore.Http;

namespace DreamLanka.Application.DTOs.User;

public class KYCUploadDto
{
    public IFormFile NICFrontPhoto { get; set; } = null!;
    public IFormFile NICBackPhoto { get; set; } = null!;
    public IFormFile SelfiePhoto { get; set; } = null!;
    public IFormFile AddressProof { get; set; } = null!;
}

