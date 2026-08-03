using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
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

    public async Task DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql =
        """
        DELETE FROM Todo
        WHERE Id = @Id;
        """;

        await connection.ExecuteAsync(sql, new { id });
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

    public async Task UpdateStatusAsync(
    Guid id,
    EStatusToDo? status,
    EPriorityToDo? priority)
    {
        var updates = new List<string>();

        if (status.HasValue)
            updates.Add("Status = @Status");

        if (priority.HasValue)
            updates.Add("Priority = @Priority");

        updates.Add("UpdatedAt = @UpdatedAt");

        var sql =
            $"""
        UPDATE Todo
        SET
            {string.Join(", ", updates)}
        WHERE Id = @Id
        """;

        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Status = status,
            Priority = priority,
            UpdatedAt = DateTime.UtcNow
        });
    }

    public async Task BulkInsertAsync(IEnumerable<ToDo> toDos)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync();

        var table = CreateTable();

        foreach (var todo in toDos)
        {
            AddRow(table, todo);
        }

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "ToDo",
            BatchSize = 1000,
            BulkCopyTimeout = 60
        };

        bulkCopy.ColumnMappings.Add("Id", "Id");
        bulkCopy.ColumnMappings.Add("Title", "Title");
        bulkCopy.ColumnMappings.Add("Description", "Description");
        bulkCopy.ColumnMappings.Add("DueDate", "DueDate");
        bulkCopy.ColumnMappings.Add("Status", "Status");
        bulkCopy.ColumnMappings.Add("Priority", "Priority");
        bulkCopy.ColumnMappings.Add("CreatedAt", "CreatedAt");
        bulkCopy.ColumnMappings.Add("UpdatedAt", "UpdatedAt");

        await bulkCopy.WriteToServerAsync(table);
    }

    private static DataTable CreateTable()
    {
        var table = new DataTable();

        table.Columns.Add("Id", typeof(Guid));
        table.Columns.Add("Title", typeof(string));
        table.Columns.Add("Description", typeof(string));
        table.Columns.Add("DueDate", typeof(DateTime));
        table.Columns.Add("Status", typeof(string));
        table.Columns.Add("Priority", typeof(string));
        table.Columns.Add("CreatedAt", typeof(DateTime));
        table.Columns.Add("UpdatedAt", typeof(DateTime));
        return table;
    }

    private static void AddRow(DataTable table, ToDo toDo)
    {
        table.Rows.Add(
                toDo.Id,
                toDo.Title,
                (object?)toDo.Description ?? DBNull.Value,
                toDo.DueDate,
                toDo.Status.ToString(),
                toDo.Priority.ToString(),
                toDo.CreatedAt,
                toDo.UpdatedAt.HasValue
                    ? toDo.UpdatedAt.Value
                    : DBNull.Value
            );
    }
}