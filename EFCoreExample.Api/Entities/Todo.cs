using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreExample.Api.Entities
{
    [Table("todos")]
    [PrimaryKey(nameof(Id))]
    public class Todo
    {
        [Column("id")]
        public long Id { get; set; }
        [Column("title")]
        public string Title { get; set; } = string.Empty;
        [Column("description")]
        public string? Description { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }
        [Column("parent_todo_id")]
        public long? ParentTodoId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
        [ForeignKey(nameof(ParentTodoId))]
        public Todo? ParentTodo { get; set; }
        public ICollection<Todo>? SubTodos { get; set; } = new List<Todo>();
    }
}
