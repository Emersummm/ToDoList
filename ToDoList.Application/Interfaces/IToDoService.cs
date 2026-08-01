using ToDoList.Application.DTOs;

namespace ToDoList.Application.Interfaces
{
    public interface IToDoService
    {
        Task<ToDoResponse> CreateToDo(CreateToDoRequest request);
        Task<List<ToDoResponse>> GetAllToDoAsyncy();
    }
}
