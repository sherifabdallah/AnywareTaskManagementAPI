using AnywareTaskManagement.Application.DTOs.Users;
using AnywareTaskManagement.Application.Interfaces;
using AnywareTaskManagement.Domain.Entities;
using AnywareTaskManagement.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AnywareTaskManagement.Application.Services;

public class UserService : IUserService
{
    private readonly IApplicationDbContext _context;

    public UserService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .OrderBy(u => u.CreatedAt)
            .ToListAsync();

        return users.Select(MapToResponse);
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var exists = await _context.Users.AnyAsync(u => u.Email == request.Email && !u.IsDeleted);
        if (exists)
            throw new ConflictException($"A user with email '{request.Email}' already exists.");

        var user = new AppUser
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return MapToResponse(user);
    }

    public async Task DeleteUserAsync(Guid userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user is null)
            throw new NotFoundException(nameof(AppUser), userId);

        // Soft delete
        user.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    private static UserResponse MapToResponse(AppUser user) =>
        new(user.Id, user.Name, user.Email, user.Role.ToString(), user.CreatedAt, user.IsDeleted);
}
