using Microsoft.AspNetCore.Http;
using ToDoList.Application.DTOs;

namespace ToDoList.Application.Interfaces
{
    public interface IToDoService
    {
        Task<ToDoResponse> CreateToDo(CreateToDoRequest request);
        Task<PagedResult<ToDoResponse>> GetAllToDoAsyncy(FilterToDoRequest request);
        Task<ToDoDetails> GetOneById(Guid id);
        Task<ToDoDetails> UpdateAsync(Guid id, UpdateToDoRequest request);
        Task DeleteAsync(Guid id);
        Task<ToDoDetails> UpdateStatusAsync(Guid id, UpdateToDoStatusRequest request);
        Task<ImportToDoResult> ImportToDoExcel(IFormFile file);
    }
}
