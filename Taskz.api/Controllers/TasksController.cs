using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Taskz.api.Dtos;
using Taskz.api.Models;
using Taskz.api.Services;
using Taskz.api.Services.Interfaces;

namespace Taskz.api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController(ITasksService tasksService) : ControllerBase
    {
        [HttpGet("GetTasks")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllTasks()
        {
            var result = await tasksService.GetAllTasksAsync();
            if (result is null) return BadRequest("No tasks found");

            return Ok(result);
        }

        [HttpGet("GetTask/{name}")] 
        public async Task<ActionResult<TaskWork>> GetTask(string name)
        {
            if (name is null) return BadRequest("Task cannot be null");
            var result = await tasksService.GetTaskByNameAsync(name);
            if (result is null) return BadRequest("No tasks found");

            return Ok(result);
        }

        [HttpDelete("DeleteTask/{id}")] 
        public async Task<ActionResult<TaskWork>> DeleteTask(string id)
        {
            if (id is null) return BadRequest("Task cannot be null");
            var result = await tasksService.DeleteTaskAsync(id);
            if (!result) return BadRequest("No tasks found");
            return Ok("Task deleted successfully");
        }

        [HttpPut("UpdateTask/{id}")] 
        public async Task<ActionResult<TaskWork>> UpdateTask(string id, TaskRequestDto task)
        {
            if (task is null) return BadRequest("Task cannot be null");
            var result = await tasksService.UpdateTaskAsync(id, task);
            if (result is null) return BadRequest("No tasks found");
            return Ok(result);
        }

        [HttpPost("CreateTask")] 
        public async Task<ActionResult<TaskWork>> CreateTask(TaskRequestDto task)
        {
            if (task is null) return BadRequest("Task cannot be null");
            var result = await tasksService.CreateTaskAsync(task);
            if (result is null) return BadRequest("No tasks found");
            return Ok(result);
        }

        [HttpGet("test-delete/{id}")]
        public IActionResult TestDelete(string id)
        {
            return Ok("Hit");
        }
    }
}
