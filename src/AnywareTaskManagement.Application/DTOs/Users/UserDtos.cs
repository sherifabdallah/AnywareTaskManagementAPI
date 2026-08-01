using AnywareTaskManagement.Domain.Enums;

namespace AnywareTaskManagement.Application.DTOs.Users;

public record CreateUserRequest(string Name, string Email, string Password, UserRole Role = UserRole.User);

public record UserResponse(
    Guid Id,
    string Name,
    string Email,
    string Role,
    DateTime CreatedAt,
    bool IsDeleted);
