using AnywareTaskManagement.Domain.Enums;

namespace AnywareTaskManagement.Application.DTOs.Tasks;

public record CreateTaskRequest(
    string Title,
    string Description,
    TaskPriority Priority);

public record UpdateTaskStatusRequest(TaskItemStatus Status);

public record TaskResponse(
    Guid Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    DateTime CreatedAt,
    Guid UserId,
    bool IsProcessed);
