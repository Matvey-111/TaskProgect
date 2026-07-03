using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Models
{
    public class NotificationUser
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
