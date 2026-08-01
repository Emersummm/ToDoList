using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public class FilterToDoRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public EStatusToDo? Status { get; set; }
        public EPriorityToDo? Priority { get; set; }
    }
}
