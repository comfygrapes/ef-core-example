namespace EFCoreExample.Api.DTOs.Todo
{
    public class TodoResponseDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public int UserId { get; set; }
        public long? ParentTodoId { get; set; }
    }
}
