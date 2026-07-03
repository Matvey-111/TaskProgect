using MassTransit;
using NotificationService.Data;
using System;
using System.Collections.Generic;
using System.Text;
using UserService;

namespace NotificationService.Consumers
{
    public class UserRegisteredConsumer : IConsumer<UserRegisteredIntegrationEvent>
    {
        private readonly NotificationDbContext _db;
        public UserRegisteredConsumer(NotificationDbContext db) => _db = db;

        public async Task Consume(ConsumeContext<UserRegisteredIntegrationEvent> context)
        {
            var msg = context.Message;
            _db.Users.Add(new Models.NotificationUser { Id = msg.UserId, Email = msg.Email });
            await _db.SaveChangesAsync();
        }
    }
}
