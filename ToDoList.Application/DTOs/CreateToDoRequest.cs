using System.ComponentModel.DataAnnotations;
using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public class CreateToDoRequest
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; }
        public string? Description { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        [Required]
        public EPriorityToDo Priority { get; set; }

    }
}
