using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Taskz.api.Data;
using Taskz.api.Dtos;
using Taskz.api.Models;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Services
{
    public class TasksService(DataService dataService, IMapper mapper) : ITasksService
    {
        public async Task<TaskWork> CreateTaskAsync(TaskRequestDto task)
        {
            if (task is null) return null!;
            var taskwork = mapper.Map<TaskWork>(task);
            taskwork.Id = Guid.NewGuid();
            taskwork.TaskNumber = dataService.Tasks.Count() + 1;

            var response = await dataService.Tasks.AddAsync(taskwork);

            await dataService.SaveChangesAsync();

            return response.Entity;
        }

        public async Task<bool> DeleteTaskAsync(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            var task = await GetTaskByIdAsync(id);
            if (task is null) return false;
            var result = dataService.Tasks.Remove(task);
            await dataService.SaveChangesAsync();
            return result is not null;
        }

        public async Task<IEnumerable<TaskWork>> GetAllTasksAsync()
        {
            return await dataService.Tasks.ToListAsync();
        }

        public async Task<TaskWork> GetTaskByNameAsync(string name)
        {
            var task = await dataService.Tasks.FirstOrDefaultAsync(t => t.TaskName == name);
            if (task is null) return null!;
            return task;
        }

        public async Task<TaskWork> GetTaskByIdAsync(string id)
        {
            var task = await dataService.Tasks.FirstOrDefaultAsync(t => Convert.ToString(t.Id) == id);
            if (task is null) return null!;
            return task;
        }

        public async Task<TaskWork> UpdateTaskAsync(string id, TaskRequestDto task)
        {
            if (task is null || string.IsNullOrEmpty(task.TaskName)) return null!;
            var taskdb = await GetTaskByIdAsync(id);
            if (taskdb is null) return null!;
            taskdb.TaskName = task.TaskName;
            taskdb.ShortDescription = task.ShortDescription;
            taskdb.LongDescription = task.LongDescription;
            taskdb.StartDate = task.StartDate;
            taskdb.EndDate = task.EndDate;
            taskdb.TaskStatus = task.TaskStatus;

            await dataService.SaveChangesAsync();
            return taskdb;
        }
    }
}
