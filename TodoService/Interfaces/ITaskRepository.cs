using TodoService.DTOs;
using TodoService.Models;
using TodoService.Models.Enums;

namespace TodoService.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskModel>> GetAllTaskAsync(Guid userId);
        Task<TaskModel> GetTaskById( int taskId, Guid userId);
    

        Task AddTaskAsync(TaskModel addTask);

        Task DeleteTaskAsync(int taskId, Guid userId);

        Task UpdateStatusTaskAsync(int taskId, Guid userId, bool status);

    }
}
