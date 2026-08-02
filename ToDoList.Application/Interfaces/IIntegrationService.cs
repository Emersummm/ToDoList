using ToDoList.Application.DTOs;

namespace ToDoList.Application.Interfaces
{
    public interface IIntegrationService
    {
        Task<CreateIntegrationResponse> CreateAsync(CreateIntegrationRequest request);
    }
}
