using Dapper;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;

namespace ToDoList.Infrastructure.Repositories;

public class ToDoRepository : IToDoRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public ToDoRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task AddAsync(ToDo todo)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql =
        """
        INSERT INTO Todo
        (
            Id,
            Title,
            Description,
            DueDate,
            Status,
            Priority,
            CreatedAt,
            UpdatedAt
        )
        VALUES
        (
            @Id,
            @Title,
            @Description,
            @DueDate,
            @Status,
            @Priority,
            @CreatedAt,
            NULL
        );
        """;

        await connection.ExecuteAsync(sql, todo);
    }

    public async Task<ToDo?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql =
        """
        SELECT
            Id,
            Title,
            Description,
            DueDate,
            Status,
            Priority,
            CreatedAt,
            UpdatedAt
        FROM Todo
        WHERE Id = @Id;
        """;

        return await connection.QueryFirstOrDefaultAsync<ToDo>(sql, new { Id = id });
    }

    public async Task UpdateAsync(ToDo todo)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql =
        """
        UPDATE Todo
        SET
            Title = @Title,
            Description = @Description,
            DueDate = @DueDate,
            Status = @Status,
            Priority = @Priority,
            UpdatedAt = @UpdatedAt
        WHERE Id = @Id;
        """;

        await connection.ExecuteAsync(sql, todo);
    }

    public async Task DeleteAsync(ToDo todo)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql =
        """
        DELETE FROM Todo
        WHERE Id = @Id;
        """;

        await connection.ExecuteAsync(sql, new { todo.Id });
    }

    public async Task<PagedResult<ToDo>> GetAllAsync(
        int page,
        int pageSize,
        EStatusToDo? status,
        EPriorityToDo? priority)
    {
        using var connection = _connectionFactory.CreateConnection();

        var where = new List<string>();
        var parameters = new DynamicParameters();

        if (status.HasValue)
        {
            where.Add("Status = @Status");
            parameters.Add("Status", status.Value);
        }

        if (priority.HasValue)
        {
            where.Add("Priority = @Priority");
            parameters.Add("Priority", priority.Value);
        }

        var whereClause = where.Any()
            ? "WHERE " + string.Join(" AND ", where)
            : "";

        parameters.Add("Offset", (page - 1) * pageSize);
        parameters.Add("PageSize", pageSize);

        var sql =
        $"""
        SELECT COUNT(*)
        FROM Todo
        {whereClause};

        SELECT
            Id,
            Title,
            Description,
            DueDate,
            Status,
            Priority
        FROM Todo
        {whereClause}
        ORDER BY DueDate
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY;
        """;

        using var multi = await connection.QueryMultipleAsync(sql, parameters);

        var total = await multi.ReadSingleAsync<int>();

        var items = await multi.ReadAsync<ToDo>();

        return new PagedResult<ToDo>
        {
            Total = total,
            Items = items,
            PageIndex = page,
            PageSize = pageSize
        };
    }

    public Task BulkInsertAsync(IEnumerable<ToDo> todos)
    {
        throw new NotImplementedException();
    }
}