using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<IReadOnlyList<TodoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _todoRepository.GetAllAsync(cancellationToken);
        return items.Select(MapToDto).ToList();
    }

    public async Task<TodoDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _todoRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : MapToDto(item);
    }

    public async Task<TodoDto> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new TodoItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority
        };

        var created = await _todoRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    public async Task<bool> MarkCompleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _todoRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return false;
        }

        item.MarkComplete();
        await _todoRepository.UpdateAsync(item, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _todoRepository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return false;
        }

        await _todoRepository.DeleteAsync(item, cancellationToken);
        return true;
    }

    private static TodoDto MapToDto(TodoItem item) =>
        new(item.Id, item.Title, item.Description, item.IsCompleted, item.Priority, item.CreatedAt);
}
