using Dapper;
using Microsoft.Data.SqlClient;
using TaskAPI.Models;
namespace TaskAPI.Repositories;

    
public class TaskRepository : ITaskRepository
{
    private readonly string _connectionString;

    public TaskRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqlConnection CreateConnection() => new(_connectionString);

        public async Task<object> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        int? userId = null,
        int? categoryId = null)
    {
        using var db = CreateConnection();
        await db.OpenAsync();

        // 🔹 1. Total Records
        var countQuery = @"
            SELECT COUNT(*)
            FROM Task
            WHERE (@UserId IS NULL OR UserId = @UserId)
            AND (@CategoryId IS NULL OR CategoryId = @CategoryId)";

        var totalRecords = await db.ExecuteScalarAsync<int>(countQuery, new
        {
            UserId = userId,
            CategoryId = categoryId
        });

        // 🔹 2. Data Query (your existing one)
        var query = @"
            SELECT *
            FROM Task
            WHERE (@UserId IS NULL OR UserId = @UserId)
            AND (@CategoryId IS NULL OR CategoryId = @CategoryId)
            ORDER BY Id
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY";

        var tasks = await db.QueryAsync<TaskItem>(query, new
        {
            UserId = userId,
            CategoryId = categoryId,
            Offset = (page - 1) * pageSize,
            PageSize = pageSize
        });



        var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);


        return new
        {
            data = tasks,
            totalRecords = totalRecords,
            totalPages = totalPages,
            pageNumber = page,
            pageSize = pageSize
        };
}    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        return await db.QuerySingleOrDefaultAsync<TaskItem>(
            "SELECT * FROM Task WHERE Id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(TaskItem task)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        return await db.ExecuteScalarAsync<int>("""
            INSERT INTO Task (Title, Description, UserId, CategoryId)
            VALUES (@Title, @Description, @UserId, @CategoryId);
            SELECT CAST(SCOPE_IDENTITY() AS INT)
        """, task);
    }

    public async Task<bool> UpdateAsync(int id, TaskItem task)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        var rows = await db.ExecuteAsync("""
            UPDATE Task SET Title = @Title, Description = @Description,
                UserId = @UserId, CategoryId = @CategoryId
            WHERE Id = @Id
        """, new { task.Title, task.Description, task.UserId, task.CategoryId, Id = id });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = CreateConnection();
        await db.OpenAsync();
        var rows = await db.ExecuteAsync("DELETE FROM Task WHERE Id = @Id", new { Id = id });
        return rows > 0;
    }
}
