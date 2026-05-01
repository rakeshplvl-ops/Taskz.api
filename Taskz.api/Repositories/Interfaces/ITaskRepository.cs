using Taskz.api.Models;

namespace Taskz.api.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskWork>> GetAllAsync();
        Task<TaskWork?> GetByIdAsync(Guid id);
        Task<TaskWork> CreateAsync(TaskWork task);
        Task<TaskWork?> UpdateAsync(Guid id, TaskWork task);
        Task<bool> DeleteAsync(Guid id);
    }
}
