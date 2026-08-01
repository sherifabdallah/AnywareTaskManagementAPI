using AnywareTaskManagement.Domain.Entities;

namespace AnywareTaskManagement.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(AppUser user);
}
