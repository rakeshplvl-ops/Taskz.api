using Taskz.api.Models;

namespace Taskz.api.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskWork>> GetAllAsync(Guid userId);
        Task<TaskWork?> GetByIdAsync(Guid id, Guid userId);
        Task<TaskWork> CreateAsync(TaskWork task);
        Task<TaskWork?> UpdateAsync(Guid id, Guid userId, TaskWork task);
        Task<bool> DeleteAsync(Guid id, Guid userId);
    }
}
