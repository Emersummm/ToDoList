using Dapper;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Infrastructure.Repositories
{
    public class IntegrationRepository : IIntegrationRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public IntegrationRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task AddAsync(IntegrationClient integration)
        {
            using var connection = _connectionFactory.CreateConnection();

            var sql =
                    """
            INSERT INTO IntegrationClient
            (
                Id,
                Name,
                ApiKeyHash,
                IsActive,
                ExpiresAt,
                CreatedAt
            )
            VALUES
            (
                @Id,
                @Name,
                @ApiKeyHash,
                @IsActive,
                @ExpiresAt,
                @CreatedAt
            );
            """;

            await connection.ExecuteAsync(sql, integration);
        }
    }
}
