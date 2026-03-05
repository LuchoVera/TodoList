using System.Text.Json.Serialization;

namespace TodoList.src.Models;

public class SubItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int TodoItemId { get; set; }

    [JsonIgnore]
    public TodoItem? TodoItem { get; set; }
}
