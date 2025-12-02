using EFCoreExample.Api.DTOs.Todo;
using EFCoreExample.Api.Entities;

namespace EFCoreExample.Api.Mappers
{
    public static class TodoMapper
    {
        public static Todo ToEntity(this TodoRequestDto todoRequest)
        {
            var todo = new Todo
            {
                Title = todoRequest.Title,
                Description = todoRequest.Description,
                UserId = todoRequest.UserId,
                ParentTodoId = todoRequest.ParentTodoId
            };

            return todo;
        }

        public static TodoResponseDto ToResponseDto(this Todo todo)
        {
            var todoResponse = new TodoResponseDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                CreatedAt = todo.CreatedAt,
                UpdatedAt = todo.UpdatedAt,
                UserId = todo.UserId,
                ParentTodoId = todo.ParentTodoId
            };

            return todoResponse;
        }
    }
}
