namespace AnywareTaskManagement.Application.DTOs.Auth;

public record RegisterRequest(string Name, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, string Email, string Name, string Role);

public record UserProfileResponse(
    Guid Id,
    string Name,
    string Email,
    string Role,
    DateTime CreatedAt);
