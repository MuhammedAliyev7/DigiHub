using DigiHub.Domain.Entities;

namespace DigiHub.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(AppUser user);
}
