using Microsoft.EntityFrameworkCore;
using TodoService.Models;
using TodoService.Models.Enums;

namespace TodoService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskModel> TaskModels { get; set; }
        public Level Level { get; set; }
    }
}
