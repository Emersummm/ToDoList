using ToDoList.Domain.Entities;

namespace ToDoList.Application.Interfaces
{
    public interface IApiKeyRepository
    {
        Task<IntegrationClient?> GetByHashAsync(string hash);

        Task UpdateLastUsedAsync(Guid id);
    }
}
