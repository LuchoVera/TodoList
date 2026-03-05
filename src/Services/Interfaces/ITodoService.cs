using TodoList.src.Core.Interfaces;
using TodoList.src.Models;

namespace TodoList.src.Services.Interfaces;

public interface ITodoService : IService<TodoItem>
{
    Task MarkAsCompletedAsync(int id);
}
