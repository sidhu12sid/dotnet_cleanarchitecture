using Domain.Enums;

namespace Application.DTOs;

public record TodoDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    TodoPriority Priority,
    DateTime CreatedAt);

public record CreateTodoRequest(
    string Title,
    string? Description,
    TodoPriority Priority = TodoPriority.Medium);
