using AnywareTaskManagement.Application.DTOs.Tasks;
using AnywareTaskManagement.Application.Interfaces;
using AnywareTaskManagement.Domain.Entities;
using AnywareTaskManagement.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AnywareTaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ITaskProcessingQueue _processingQueue;

    public TaskService(
        IApplicationDbContext context,
        ICacheService cacheService,
        ITaskProcessingQueue processingQueue)
    {
        _context = context;
        _cacheService = cacheService;
        _processingQueue = processingQueue;
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request, Guid userId)
    {
        // Business rule: Prevent duplicate task titles for the same user on the same day
        var today = DateTime.UtcNow.Date;
        var duplicate = await _context.Tasks.AnyAsync(t =>
            t.UserId == userId &&
            t.Title.ToLower() == request.Title.ToLower() &&
            t.CreatedAt.Date == today);

        if (duplicate)
            throw new ConflictException(
                $"A task with title '{request.Title}' already exists for today. Duplicate tasks on the same day are not allowed.");

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            UserId = userId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        // Enqueue for background processing
        _processingQueue.Enqueue(task.Id);

        return MapToResponse(task);
    }

    public async Task<TaskResponse> GetTaskByIdAsync(Guid taskId, Guid userId)
    {
        var cacheKey = $"task:{taskId}";

        // Try to retrieve from cache first
        var cached = await _cacheService.GetAsync<TaskResponse>(cacheKey);
        if (cached is not null)
            return cached;

        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
            throw new NotFoundException(nameof(TaskItem), taskId);

        var response = MapToResponse(task);

        // Cache result with 5-minute TTL
        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5));

        return response;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync(Guid userId)
    {
        // Business rule: Sort by Priority descending (High first), then CreatedAt ascending
        var tasks = await _context.Tasks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .ToListAsync();

        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse> UpdateTaskStatusAsync(Guid taskId, UpdateTaskStatusRequest request, Guid userId)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
            throw new NotFoundException(nameof(TaskItem), taskId);

        task.Status = request.Status;
        await _context.SaveChangesAsync();

        // Invalidate Redis cache for this task
        await _cacheService.RemoveAsync($"task:{taskId}");

        return MapToResponse(task);
    }

    private static TaskResponse MapToResponse(TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Status.ToString(),
            task.Priority.ToString(),
            task.CreatedAt,
            task.UserId,
            task.IsProcessed);
}
