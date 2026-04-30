using Taskz.api.Dtos;
using Taskz.api.Models;

namespace Taskz.api.Services.Interfaces
{
    public interface ITasksService
    {
        Task<IEnumerable<TaskWork>> GetAllTasksAsync();
        Task<TaskWork?> GetTaskByNameAsync(string name);
        Task<TaskWork?> GetTaskByIdAsync(string name);
        Task<TaskWork?> CreateTaskAsync(TaskRequestDto task);
        Task<TaskWork?> UpdateTaskAsync(string id, TaskRequestDto task);
        Task<bool> DeleteTaskAsync(string name);
    }
}
