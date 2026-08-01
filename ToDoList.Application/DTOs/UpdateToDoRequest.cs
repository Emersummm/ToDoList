using System.ComponentModel.DataAnnotations;
using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public class UpdateToDoRequest
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime DueDate { get; set; }

        public EStatusToDo Status { get; set; }

        public EPriorityToDo Priority { get; set; }
    }
}
