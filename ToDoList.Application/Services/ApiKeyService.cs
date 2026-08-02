using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Services
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly IApiKeyRepository _repository;
        private readonly IHashService _hashService;

        public ApiKeyService(
            IApiKeyRepository repository,
            IHashService hashService)
        {
            _repository = repository;
            _hashService = hashService;
        }

        public async Task<IntegrationClient?> ValidateAsync(string apiKey)
        {
            var hash = _hashService.ComputeHash(apiKey);

            var client = await _repository.GetByHashAsync(hash);

            if (client is null)
                return null;

            if (!client.IsActive)
                return null;

            if (client.ExpiresAt.HasValue &&
                client.ExpiresAt < DateTime.UtcNow)
                return null;

            await _repository.UpdateLastUsedAsync(client.Id);

            return client;
        }
    }
}
