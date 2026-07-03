using Microsoft.EntityFrameworkCore;
using NotificationService.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Data
{
    public class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
    {
        public DbSet<NotificationUser> Users { get; set; }
        public DbSet<TaskNotification> Tasks { get; set; }

    }
}
