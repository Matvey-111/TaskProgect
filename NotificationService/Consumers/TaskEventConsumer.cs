using Contract;
using MassTransit;
using NotificationService.Data;
using NotificationService.Models;
using System;
using System.Collections.Generic;
using System.Text;
using TodoService;

namespace NotificationService.Consumers
{
    public class TaskEventConsumer : IConsumer<TaskCreatedIntegrationEvent>, IConsumer<TaskStatusChangedIntegrationEvent>
    {
        private readonly NotificationDbContext _db;
        public TaskEventConsumer(NotificationDbContext db) => _db = db;


        public async Task Consume(ConsumeContext<TaskCreatedIntegrationEvent> context)
        {
            var msg = context.Message;
            _db.Tasks.Add(new TaskNotification { Id = msg.TaskId, UserId = msg.UserId, Title = msg.Title, IsCompleted = false });
            await _db.SaveChangesAsync();
        }

        public async Task Consume(ConsumeContext<TaskStatusChangedIntegrationEvent> context)
        {
            var msg = context.Message;
            var task =  _db.Tasks.FirstOrDefault(t => t.Id == msg.TaskId);
            if (task != null)
            {
                task.IsCompleted = msg.IsCompleted;
                await _db.SaveChangesAsync();
            }
        }
    }
}
