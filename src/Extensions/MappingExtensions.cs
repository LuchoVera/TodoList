using TodoList.src.DTOs;
using TodoList.src.Models;

namespace TodoList.src.Extensions;

public static class MappingExtensions
{
    public static TodoItem ToDomain(this CreateTodoDto dto)
    {
        return new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            SubItems = dto.SubItems.Select(s => new SubItem
            {
                Title = s.Title,
                Description = s.Description,
                IsCompleted = false
            }).ToList()
        };
    }

    public static TodoItem ToDomain(this UpdateTodoDto dto, int id)
    {
        return new TodoItem
        {
            Id = id,
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted
        };
    }

    public static TodoDto ToDto(this TodoItem item)
    {
        return new TodoDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            SubItems = item.SubItems.Select(s => new SubItemDto
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IsCompleted = s.IsCompleted
            }).ToList()
        };
    }
}
