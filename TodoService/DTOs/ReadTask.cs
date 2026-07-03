using TodoService.Models.Enums;

namespace TodoService.DTOs
{
    public class ReadTask
    {
        public string Title { get; set; }
        public int HowManyHoursToCompleat { get; set; } = 1;
        public Level Level { get; set; } = Level.Normal;
    }
}
