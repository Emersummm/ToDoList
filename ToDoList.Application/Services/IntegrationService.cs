using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Services
{
    public class IntegrationService : IIntegrationService
    {
        private readonly IIntegrationRepository _repository;
        private readonly IApiKeyGenerator _generator;
        private readonly IHashService _hashService;

        public IntegrationService(
            IIntegrationRepository repository,
            IApiKeyGenerator generator,
            IHashService hashService)
        {
            _repository = repository;
            _generator = generator;
            _hashService = hashService;
        }

        public async Task<CreateIntegrationResponse> CreateAsync(CreateIntegrationRequest request)
        {
            var apiKey = _generator.Generate();

            var integration = new IntegrationClient
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                ApiKeyHash = _hashService.ComputeHash(apiKey),
                IsActive = true,
                ExpiresAt = request.ExpiresAt,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(integration);

            return new CreateIntegrationResponse
            {
                Id = integration.Id,
                Name = integration.Name,
                ApiKey = apiKey
            };
        }
    }
}
