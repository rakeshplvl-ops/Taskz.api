using Microsoft.EntityFrameworkCore;
using Taskz.api.Data;
using Taskz.api.Models;
using Taskz.api.Repositories.Interfaces;

namespace Taskz.api.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskWork>> GetAllAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TaskWork?> GetByIdAsync(string id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<TaskWork> CreateAsync(TaskWork task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskWork?> UpdateAsync(string id, TaskWork task)
        {
            var existing = await _context.Tasks.FindAsync(id);
            if (existing == null) return null;

            existing.TaskName = task.TaskName;
            existing.ShortDescription = task.ShortDescription;
            existing.LongDescription = task.LongDescription;
            existing.TaskStatus = task.TaskStatus;
            existing.StartDate = task.StartDate;
            existing.EndDate = task.EndDate;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
