using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public class ToDoResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public EStatusToDo Status { get; set; }
        public EPriorityToDo Priority { get; set; }
    }
}
