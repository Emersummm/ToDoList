using ToDoList.Domain.Entities;

namespace ToDoList.Application.Interfaces
{
    public interface IApiKeyService
    {
        Task<IntegrationClient?> ValidateAsync(string apiKey);
    }
}
