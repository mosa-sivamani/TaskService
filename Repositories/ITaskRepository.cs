using TaskAPI.Models;

namespace TaskAPI.Repositories;

public interface ITaskRepository
{
    Task<object> GetAllAsync(int page, int pageSize, int? userId, int? categoryId);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<int> CreateAsync(TaskItem task);
    Task<bool> UpdateAsync(int id, TaskItem task);
    Task<bool> DeleteAsync(int id);
}
