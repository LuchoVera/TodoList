using Microsoft.AspNetCore.Mvc;
using TodoList.src.DTOs;
using TodoList.src.Extensions;
using TodoList.src.Services.Interfaces;

namespace TodoList.src.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoDto>>> GetAll()
        {
            var todos = await _todoService.GetAllAsync();
            return Ok(todos.Select(t => t.ToDto()));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoDto>> GetById(int id)
        {
            var todo = await _todoService.GetByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo.ToDto());
        }

        [HttpPost]
        public async Task<ActionResult<TodoDto>> Create(CreateTodoDto todoDto)
        {
            var todoDomain = todoDto.ToDomain();

            var createdTodo = await _todoService.CreateAsync(todoDomain);

            return CreatedAtAction(nameof(GetById), new { id = createdTodo.Id }, createdTodo.ToDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTodoDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var todoToUpdate = updateDto.ToDomain(id);

            try
            {
                await _todoService.UpdateAsync(id, todoToUpdate);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"No se encontró la tarea con ID {id}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _todoService.DeleteAsync(id);
            return NoContent();
        }
    }
}
