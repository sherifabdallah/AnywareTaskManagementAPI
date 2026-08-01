using AnywareTaskManagement.Domain.Entities;
using AnywareTaskManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AnywareTaskManagement.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Seed admin user only if it doesn't exist
        var adminEmail = "admin@anyware.com";
        var adminExists = await context.Users.AnyAsync(u => u.Email == adminEmail);

        if (!adminExists)
        {
            var admin = new AppUser
            {
                Name = "System Admin",
                Email = adminEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(admin);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded default admin user: {Email}", adminEmail);
        }
        else
        {
            logger.LogInformation("Admin user already exists. Skipping seed.");
        }
    }
}
