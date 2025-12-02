using EFCoreExample.Api.DTOs.Todo;
using EFCoreExample.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreExample.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }
        
        private readonly ITodoService _todoService;

        // GET: api/todo/children/1
        [HttpGet("children/{id:long}")]
        public async Task<ActionResult<IEnumerable<TodoResponseDto>>> GetChildTodos(long id)
        {
            var todos = await _todoService.GetTodosByParentId(id);

            return Ok(todos);
        }

        // GET: api/todo/user/1
        [HttpGet("user/{id:int}")]
        public async Task<ActionResult<IEnumerable<TodoResponseDto>>> GetUserTodos(int id)
        {
            var todos = await _todoService.GetTodosByUserId(id);

            return Ok(todos);
        }

        // GET: api/todo/1
        [HttpGet("{id:long}")]
        public async Task<ActionResult<TodoResponseDto>> GetTodo(long id)
        {
            var todo = await _todoService.GetTodoById(id);
            if (todo == null)
                return NotFound();

            return Ok(todo);
        }

        // POST: api/todo
        [HttpPost]
        public async Task<ActionResult<TodoResponseDto>> CreateTodo([FromBody] TodoRequestDto todo)
        {
            var created = await _todoService.Create(todo);

            return CreatedAtAction(nameof(GetTodo), new { id = created.Id }, created);
        }

        // PUT: api/todo/1
        [HttpPut("{id:long}")]
        public async Task<ActionResult<TodoResponseDto>> UpdateTodo(long id, [FromBody] TodoRequestDto todo)
        {
            var updatedTodo = await _todoService.Update(id, todo);
            if (updatedTodo == null)
                return NotFound();

            return Ok(updatedTodo);
        }

        // DELETE: api/todo/1
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteTodo(long id)
        {
            var deleted = await _todoService.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
