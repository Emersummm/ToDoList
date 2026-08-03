using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public class UpdateToDoStatusRequest
    {
        public EStatusToDo? Status { get; set; }

        public EPriorityToDo? Priority { get; set; }
    }
}
