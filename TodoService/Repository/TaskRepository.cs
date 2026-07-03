using Microsoft.EntityFrameworkCore;
using TodoService.Data;
using TodoService.DTOs;
using TodoService.Interfaces;
using System.Linq;
using TodoService.Models;
using TodoService.Models.Enums;

namespace TodoService.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _appDbContext;

        public TaskRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task AddTaskAsync(TaskModel task)
        { 

            _appDbContext.TaskModels.Add(task);
            await _appDbContext.SaveChangesAsync(); 
        }

        public async Task DeleteTaskAsync(int taskId, Guid userId)
        {
            var user = await _appDbContext.TaskModels.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
            if (user != null)
            {
                _appDbContext.TaskModels.Remove(user);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TaskModel>> GetAllTaskAsync(Guid userId)
        {
            var tasks = await _appDbContext.TaskModels.Where(t => t.UserId == userId).ToListAsync();
            return tasks;
        }

        public async Task<TaskModel> GetTaskById(int taskId, Guid userId)
        {
            var tasks = await _appDbContext.TaskModels.FirstOrDefaultAsync( t => t.Id == taskId && t.UserId == userId);

            return tasks;
        }
        public async Task UpdateStatusTaskAsync(int taskId, Guid userId, bool status)
        {
            var tasks = await _appDbContext.TaskModels.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

            tasks.Status = status;

            _appDbContext.Update(tasks);
            await _appDbContext.SaveChangesAsync();   

        }
    }
}
