using AnywareTaskManagement.Application.Interfaces;
using AnywareTaskManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AnywareTaskManagement.Infrastructure.BackgroundProcessing;

/// <summary>
/// Background service that dequeues task IDs and simulates processing.
/// In a real system this would call an external service or run complex business logic.
/// Here it marks the task as IsProcessed = true after a simulated delay.
/// </summary>
public class TaskProcessingWorker : BackgroundService
{
    private readonly ITaskProcessingQueue _queue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TaskProcessingWorker> _logger;

    public TaskProcessingWorker(
        ITaskProcessingQueue queue,
        IServiceProvider serviceProvider,
        ILogger<TaskProcessingWorker> logger)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TaskProcessingWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            if (_queue.TryDequeue(out var taskId))
            {
                await ProcessTaskAsync(taskId, stoppingToken);
            }
            else
            {
                // No items in queue — wait a bit before polling again
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }

        _logger.LogInformation("TaskProcessingWorker stopped.");
    }

    private async Task ProcessTaskAsync(Guid taskId, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing task {TaskId}...", taskId);

        // Simulate some processing time (e.g., calling an external service)
        await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var task = await context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
        if (task is not null)
        {
            task.IsProcessed = true;
            await context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Task {TaskId} processed successfully.", taskId);
        }
        else
        {
            _logger.LogWarning("Task {TaskId} not found during processing.", taskId);
        }
    }
}
