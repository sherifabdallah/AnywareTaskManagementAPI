using AnywareTaskManagement.Application.DTOs.Tasks;

namespace AnywareTaskManagement.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request, Guid userId);
    Task<TaskResponse> GetTaskByIdAsync(Guid taskId, Guid userId);
    Task<IEnumerable<TaskResponse>> GetAllTasksAsync(Guid userId);
    Task<TaskResponse> UpdateTaskStatusAsync(Guid taskId, UpdateTaskStatusRequest request, Guid userId);
}
