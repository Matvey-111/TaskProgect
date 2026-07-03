using AutoMapper;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoService.DTOs;
using TodoService.Interfaces;
using TodoService.Models;

namespace TodoService.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskRepository taskRepository;
        private readonly IMapper mapper;
        private readonly IPublishEndpoint publishEndpoint;

        public TaskController(ITaskRepository taskRepository, IMapper mapper, IPublishEndpoint publishEndpoint)
        {
            this.taskRepository = taskRepository;
            this.mapper = mapper;
            this.publishEndpoint = publishEndpoint;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }
            var tasks = await taskRepository.GetAllTaskAsync(userId);
            return Ok(); 
        }

        [HttpPost]
        public async Task<IActionResult> AddNewTask([FromBody] AddTask addTask)
        {
            Guid userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var task = new TaskModel
            {
                Title = addTask.Title,
                Description = addTask.Description,
                HowManyHoursToCompleat = addTask.HowManyHoursToCompleat,
                Level= addTask.Level,
                UserId = userId

            };

            await publishEndpoint.Publish(new TaskStatusChangedIntegrationEvent(TaskId: task.Id,
            IsCompleted: task.Status));
            await taskRepository.AddTaskAsync(task);

            return Ok(task);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int taskId, bool status)
        {
            Guid userId = GetCurrentUserId();
            var task = taskRepository.UpdateStatusTaskAsync(taskId, userId, status);

            await publishEndpoint.Publish(new TaskStatusChangedIntegrationEvent(
                TaskId: task.Id,
                IsCompleted: task.IsCompleted
            ));

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            Guid userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            await taskRepository.DeleteTaskAsync(taskId, userId);

            return Ok();
        }

        private Guid GetCurrentUserId()
        {

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            return Guid.Parse(userIdStr);
        }
    }
}
