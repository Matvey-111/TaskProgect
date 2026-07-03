using System.Net.Http.Headers;
using TodoService.Models.Enums;

namespace TodoService.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; } = false;
        public int HowManyHoursToCompleat { get; set; } = 1;
        public Level Level { get; set; } = Level.Normal;
        public Guid UserId { get; set; }


    }
}
