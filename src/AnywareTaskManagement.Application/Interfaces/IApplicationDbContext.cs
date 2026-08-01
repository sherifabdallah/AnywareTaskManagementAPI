using AnywareTaskManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnywareTaskManagement.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<TaskItem> Tasks { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
