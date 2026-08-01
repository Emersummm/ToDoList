using ToDoList.Domain.Entities;

namespace ToDoList.Application.Interfaces
{
    public interface IToDoRepository
    {
        Task AddAsync(ToDo toDo);
        Task<List<ToDo>> GetAllAsync();
    }
}
