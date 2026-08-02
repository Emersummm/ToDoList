using ToDoList.Domain.Entities;

namespace ToDoList.Application.Interfaces
{
    public interface IIntegrationRepository
    {
        Task AddAsync(IntegrationClient integration);
    }
}
