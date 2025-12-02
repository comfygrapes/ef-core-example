namespace EFCoreExample.Api.DTOs.Todo
{
    public class TodoRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int UserId { get; set; }
        public long? ParentTodoId { get; set; }
    }
}
