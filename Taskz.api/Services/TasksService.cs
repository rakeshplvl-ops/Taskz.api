using AutoMapper;
using Taskz.api.Dtos;
using Taskz.api.Models;
using Taskz.api.Repositories.Interfaces;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Services
{
    public class TaskService : ITasksService
    {
        private readonly ITaskRepository _repository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<TaskWork?> CreateTaskAsync(TaskRequestDto task, Guid userId)
        {
            var taskWork = _mapper.Map<TaskWork>(task);

            taskWork.Id = Guid.NewGuid();
            taskWork.UserId = userId; // Assign the user ID

            return await _repository.CreateAsync(taskWork);
        }

        public async Task<bool> DeleteTaskAsync(Guid id, Guid userId)
        {
            return await _repository.DeleteAsync(id, userId);
        }

        public async Task<IEnumerable<TaskWork>> GetAllTasksAsync(Guid userId)
        {
            return await _repository.GetAllAsync(userId);
        }

        public async Task<TaskWork?> GetTaskByNameAsync(string name, Guid userId)
        {
            var tasks = await _repository.GetAllAsync(userId);
            return tasks.FirstOrDefault(t => t.TaskName == name);
        }

        public async Task<TaskWork?> GetTaskByIdAsync(Guid id, Guid userId)
        {
            return await _repository.GetByIdAsync(id, userId);
        }

        public async Task<TaskWork?> UpdateTaskAsync(Guid id, TaskRequestDto task, Guid userId)
        {
            if (task == null || string.IsNullOrEmpty(task.TaskName))
                return null!;

            var existing = await _repository.GetByIdAsync(id, userId);
            if (existing == null)
                return null!;

            existing.TaskName = task.TaskName;
            existing.ShortDescription = task.ShortDescription;
            existing.LongDescription = task.LongDescription;
            existing.StartDate = task.StartDate;
            existing.EndDate = task.EndDate;
            existing.TaskStatus = task.TaskStatus;

            return await _repository.UpdateAsync(id, userId, existing);
        }
    }
}
