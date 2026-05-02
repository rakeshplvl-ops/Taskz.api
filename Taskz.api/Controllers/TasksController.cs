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
    public class TasksController(ITasksService tasksService, ILogger<TasksController> _logger) : ControllerBase
    {

        [HttpGet("GetTasks")]
        public async Task<ActionResult<IEnumerable<TaskWork>>> GetAllTasks()
        {
            var userId = GetUserId();
            var result = await tasksService.GetAllTasksAsync(userId);
            return Ok(result);
        }

        [HttpGet("GetTask/{taskid}")] 
        public async Task<ActionResult<TaskWork>> GetTask(Guid taskid)
        {
            var userId = GetUserId();
            var result = await tasksService.GetTaskByIdAsync(taskid, userId);
            if (result is null) return NotFound("Task not found");

            return Ok(result);
        }

        [HttpDelete("DeleteTask/{id}")] 
        public async Task<ActionResult> DeleteTask(Guid id)
        {
            var userId = GetUserId();
            _logger.LogInformation("Deleting task: {TaskId} for user {UserId}", id, userId);
            var result = await tasksService.DeleteTaskAsync(id, userId);
            if (!result) return NotFound("Task not found or unauthorized");
            return Ok("Task deleted successfully");
        }

        [HttpPut("UpdateTask/{id}")] 
        public async Task<ActionResult<TaskWork>> UpdateTask(Guid id, TaskRequestDto task)
        {
            var userId = GetUserId();
            _logger.LogInformation("Updating task: {TaskName} for user {UserId}", task.TaskName, userId);
            var result = await tasksService.UpdateTaskAsync(id, task, userId);
            if (result is null) return NotFound("Task not found or unauthorized");
            return Ok(result);
        }

        [HttpPost("CreateTask")] 
        public async Task<ActionResult<TaskWork>> CreateTask(TaskRequestDto task)
        {
            var userId = GetUserId();
            _logger.LogInformation("Creating task: {TaskName} for user {UserId}", task.TaskName, userId);
            var result = await tasksService.CreateTaskAsync(task, userId);
            if (result is null) return BadRequest("Task creation failed");
            return Ok(new
            {
                message = "Task created successfully",
                data = result
            });
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            {
                throw new UnauthorizedAccessException("User ID not found in token");
            }
            return userId;
        }
    }
}
