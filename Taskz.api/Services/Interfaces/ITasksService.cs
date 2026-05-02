using Taskz.api.Dtos;
using Taskz.api.Models;

namespace Taskz.api.Services.Interfaces
{
    public interface ITasksService
    {
        Task<IEnumerable<TaskWork>> GetAllTasksAsync(Guid userId);
        Task<TaskWork?> GetTaskByNameAsync(string name, Guid userId);
        Task<TaskWork?> GetTaskByIdAsync(Guid Id, Guid userId);
        Task<TaskWork?> CreateTaskAsync(TaskRequestDto task, Guid userId);
        Task<TaskWork?> UpdateTaskAsync(Guid id, TaskRequestDto task, Guid userId);
        Task<bool> DeleteTaskAsync(Guid id, Guid userId);
    }
}
