using Microsoft.EntityFrameworkCore;
using TodoList.src.Models;

namespace TodoList.src.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }

    public DbSet<TodoItem> TodoItems { get; set; }
    public DbSet<SubItem> SubItems { get; set; }
}
