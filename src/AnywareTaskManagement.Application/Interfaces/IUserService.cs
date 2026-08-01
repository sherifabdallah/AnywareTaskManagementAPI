using AnywareTaskManagement.Application.DTOs.Users;

namespace AnywareTaskManagement.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserResponse>> GetAllUsersAsync();
    Task<UserResponse> CreateUserAsync(CreateUserRequest request);
    Task DeleteUserAsync(Guid userId);
}
