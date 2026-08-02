using Dapper;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Infrastructure.Repositories
{
    public class ApiKeyRepository : IApiKeyRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public ApiKeyRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IntegrationClient?> GetByHashAsync(string hash)
        {
            using var connection = _connectionFactory.CreateConnection();

            var sql =
            """
            SELECT
                Id,
                Name,
                ApiKeyHash,
                IsActive,
                ExpiresAt,
                CreatedAt,
                LastUsedAt
            FROM IntegrationClient
            WHERE ApiKeyHash = @Hash;
            """;

            return await connection.QueryFirstOrDefaultAsync<IntegrationClient>(
                sql,
                new { Hash = hash });
        }

        public async Task UpdateLastUsedAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var sql =
                """
            UPDATE IntegrationClient
            SET LastUsedAt = SYSUTCDATETIME()
            WHERE Id = @Id
            """;

            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
