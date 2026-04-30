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

        public async Task<TaskWork?> CreateTaskAsync(TaskRequestDto task)
        {
            var taskWork = _mapper.Map<TaskWork>(task);

            taskWork.Id = Guid.NewGuid();

            // optional: if you still want TaskNumber
            var allTasks = await _repository.GetAllAsync();

            return await _repository.CreateAsync(taskWork);
        }

        public async Task<bool> DeleteTaskAsync(string id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TaskWork>> GetAllTasksAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TaskWork?> GetTaskByNameAsync(string name)
        {
            var tasks = await _repository.GetAllAsync();
            return tasks.FirstOrDefault(t => t.TaskName == name);
        }

        public async Task<TaskWork?> GetTaskByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<TaskWork?> UpdateTaskAsync(string id, TaskRequestDto task)
        {
            if (task == null || string.IsNullOrEmpty(task.TaskName))
                return null!;

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return null!;

            existing.TaskName = task.TaskName;
            existing.ShortDescription = task.ShortDescription;
            existing.LongDescription = task.LongDescription;
            existing.StartDate = task.StartDate;
            existing.EndDate = task.EndDate;
            existing.TaskStatus = task.TaskStatus;

            return await _repository.UpdateAsync(id, existing);
        }
    }
}
