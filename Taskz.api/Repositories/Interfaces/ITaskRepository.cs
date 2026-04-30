using Taskz.api.Models;

namespace Taskz.api.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskWork>> GetAllAsync();
        Task<TaskWork?> GetByIdAsync(string id);
        Task<TaskWork> CreateAsync(TaskWork task);
        Task<TaskWork?> UpdateAsync(string id, TaskWork task);
        Task<bool> DeleteAsync(string id);
    }
}
