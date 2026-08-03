using ToDoList.Application.DTOs;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;

namespace ToDoList.Application.Interfaces
{
    public interface IToDoRepository
    {
        Task AddAsync(ToDo toDo);
        Task<PagedResult<ToDo>> GetAllAsync(int page,
            int total,
            EStatusToDo? status,
            EPriorityToDo? priority);
        Task<ToDo?> GetByIdAsync(Guid id);
        Task UpdateAsync(ToDo toDo);
        Task DeleteAsync(Guid id);
        Task BulkInsertAsync(IEnumerable<ToDo> toDos);
        Task UpdateStatusAsync(Guid id, EStatusToDo? status, EPriorityToDo? priority);
    }
}
