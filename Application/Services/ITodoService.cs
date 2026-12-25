using Application.DTOs;

namespace Application.Services;

public interface ITodoService
{
    Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoDto> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);
    Task<bool> MarkCompleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
