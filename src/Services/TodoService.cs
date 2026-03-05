using TodoList.src.Core.Interfaces;
using TodoList.src.Core.Services;
using TodoList.src.Models;
using TodoList.src.Repositories.Interfaces;
using TodoList.src.Services.Interfaces;

namespace TodoList.src.Services;

public class TodoService : Service<TodoItem>, ITodoService
{

    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository) : base(todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task MarkAsCompletedAsync(int id)
    {
        var todo = await _todoRepository.GetByIdWithDetailsAsync(id);
        if (todo == null)
        {
            throw new KeyNotFoundException($"Todo item with id {id} not found.");
        }

        if (todo.SubItems.Any(s => !s.IsCompleted))
        {
            throw new InvalidOperationException("Cannot mark this item as completed because it has sub-items that are not completed.");
        }
        todo.IsCompleted = true;
        await _todoRepository.UpdateAsync(id, todo);
    }

    public override async Task UpdateAsync(int id, TodoItem entity)
    {
        if (id != entity.Id)
        {
            throw new ArgumentException("ID mismatch.");
        }

        await base.UpdateAsync(id, entity);
    }

    public override async Task<TodoItem> CreateAsync(TodoItem entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.IsCompleted = false;
        return await base.CreateAsync(entity);
    }

    public override async Task<TodoItem?> GetByIdAsync(int id)
    {
        return await _todoRepository.GetByIdWithDetailsAsync(id);
    }

    public override async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        return await _todoRepository.GetAllWithDetailsAsync();
    }
}
