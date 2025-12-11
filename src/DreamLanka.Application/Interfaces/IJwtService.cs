using DreamLanka.Domain.Entities;

namespace DreamLanka.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
    Guid? ValidateToken(string token);
}


