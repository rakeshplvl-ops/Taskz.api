using Taskz.api.Dtos;
using Taskz.api.Models;

namespace Taskz.api.Services.Interfaces
{
    public interface ITasksService
    {
        Task<IEnumerable<TaskWork>> GetAllTasksAsync();
        Task<TaskWork?> GetTaskByNameAsync(string name);
        Task<TaskWork?> GetTaskByIdAsync(Guid Id);
        Task<TaskWork?> CreateTaskAsync(TaskRequestDto task);
        Task<TaskWork?> UpdateTaskAsync(Guid id, TaskRequestDto task);
        Task<bool> DeleteTaskAsync(Guid name);
    }
}
