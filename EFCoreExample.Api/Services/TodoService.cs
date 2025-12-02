using EFCoreExample.Api.Data;
using EFCoreExample.Api.DTOs.Todo;
using EFCoreExample.Api.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EFCoreExample.Api.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponseDto>> GetTodosByUserId(int userId);
        Task<IEnumerable<TodoResponseDto>> GetTodosByParentId(long parentTodoId);
        Task<TodoResponseDto?> GetTodoById(long id);
        Task<TodoResponseDto> Create(TodoRequestDto todo);
        Task<TodoResponseDto?> Update(long id, TodoRequestDto todo);
        Task<bool> Delete(long id);
    }

    public class TodoService : ITodoService
    {
        public TodoService(AppDbContext context)
        {
            _context = context;
        }
        
        private readonly AppDbContext _context;

        public async Task<IEnumerable<TodoResponseDto>> GetTodosByParentId(long parentTodoId)
        {
            var todos = await _context.Todos
                .AsNoTracking()
                .Where(t => t.ParentTodoId == parentTodoId)
                .ToListAsync();

            return todos.Select(t => t.ToResponseDto());
        }

        public async Task<IEnumerable<TodoResponseDto>> GetTodosByUserId(int userId)
        {
            var todos = await _context.Todos
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return todos.Select(t => t.ToResponseDto());
        }

        public async Task<TodoResponseDto?> GetTodoById(long id)
        {
            var entity = await _context.Todos
                .FindAsync(id);

            return entity?.ToResponseDto();
        }

        public async Task<TodoResponseDto> Create(TodoRequestDto todo)
        {
            var entry = await _context.Todos.AddAsync(todo.ToEntity());

            await _context.SaveChangesAsync();

            return entry.Entity.ToResponseDto();
        }

        public async Task<TodoResponseDto?> Update(long id, TodoRequestDto todo)
        {
            var existingTodo = await _context.Todos.FindAsync(id);

            if (existingTodo == null) return null;

            existingTodo.Title = todo.Title;
            existingTodo.Description = todo.Description;
            existingTodo.UpdatedAt = DateTime.UtcNow;
            existingTodo.ParentTodoId = todo.ParentTodoId;

            await _context.SaveChangesAsync();

            return existingTodo.ToResponseDto();
        }

        public async Task<bool> Delete(long id)
        {
            var existingTodo = await _context.Todos.FindAsync(id);

            if (existingTodo == null) return false;

            _context.Todos.Remove(existingTodo);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
