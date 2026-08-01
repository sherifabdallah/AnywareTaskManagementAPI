using System.Collections.Concurrent;
using AnywareTaskManagement.Application.Interfaces;

namespace AnywareTaskManagement.Infrastructure.BackgroundProcessing;

/// <summary>
/// In-process queue using a thread-safe ConcurrentQueue.
/// Task IDs are enqueued here when a task is created,
/// and the TaskProcessingWorker dequeues and processes them.
/// </summary>
public class TaskProcessingQueue : ITaskProcessingQueue
{
    private readonly ConcurrentQueue<Guid> _queue = new();

    public void Enqueue(Guid taskId)
    {
        _queue.Enqueue(taskId);
    }

    public bool TryDequeue(out Guid taskId)
    {
        return _queue.TryDequeue(out taskId);
    }
}
