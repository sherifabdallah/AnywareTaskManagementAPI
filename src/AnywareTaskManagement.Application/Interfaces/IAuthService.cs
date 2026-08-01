using AnywareTaskManagement.Application.DTOs.Auth;

namespace AnywareTaskManagement.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UserProfileResponse> GetCurrentUserAsync(Guid userId);
}
