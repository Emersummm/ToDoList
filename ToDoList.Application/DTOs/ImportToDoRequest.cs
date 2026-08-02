using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public class ImportToDoRequest
    {
        public int RowNumber { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime DueDate { get; set; }

        public EPriorityToDo Priority { get; set; }
    }
}
