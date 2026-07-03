using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Models
{
    public class TaskNotification
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
