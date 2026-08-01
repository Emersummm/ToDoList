using ToDoList.Domain.Enums;

namespace ToDoList.Application.DTOs
{
    public record ToDoResponse
    (
        Guid Id,
        string Title,
        string? Description,
        DateTime DueDate,
        EStatusToDo Status,
        EPriorityToDo Priority
    );
}
