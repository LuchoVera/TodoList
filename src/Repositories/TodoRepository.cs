using Microsoft.EntityFrameworkCore;
using TodoList.src.Core.Repositories;
using TodoList.src.Data;
using TodoList.src.Models;
using TodoList.src.Repositories.Interfaces;

namespace TodoList.src.Repositories;

public class TodoRepository : Repository<TodoItem>, ITodoRepository
{
    public TodoRepository(AppDbContext context) : base(context)
    { }
    public async Task<IEnumerable<TodoItem>> GetAllWithDetailsAsync()
    {
        return await _context.TodoItems
            .Include(t => t.SubItems)
            .ToListAsync();
    }

    public async Task<TodoItem?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.TodoItems
            .Include(t => t.SubItems)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
}
