namespace AnywareTaskManagement.Application.Interfaces;

public interface ITaskProcessingQueue
{
    void Enqueue(Guid taskId);
    bool TryDequeue(out Guid taskId);
}
