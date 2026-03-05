using TodoList.src.Core.Interfaces;
using TodoList.src.Models;

namespace TodoList.src.Repositories.Interfaces;

public interface ITodoRepository : IRepository<TodoItem>
{
    Task<TodoItem?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<TodoItem>> GetAllWithDetailsAsync();
}
