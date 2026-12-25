using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class TodoItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    public void MarkComplete()
    {
        IsCompleted = true;
    }
}
