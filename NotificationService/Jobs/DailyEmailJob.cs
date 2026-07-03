using NotificationService.Data;
using NotificationService.Interfaces;
using Quartz;
using System.Text;
using NotificationService.Data;
using NotificationService.Services;
using Microsoft.EntityFrameworkCore;

namespace NotificationService.Jobs
{
    public class DailyEmailJob : IJob
    {
        private readonly NotificationDbContext _db;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<DailyEmailJob> _logger;

        public DailyEmailJob(NotificationDbContext db, IEmailSender emailSender, ILogger<DailyEmailJob> logger)
        {
            _db = db;
            _emailSender = emailSender;
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Запуск утренней рассылки планов задач...");

            
            var activeTasksGrouped =  _db.Tasks
                .Where(t => !t.IsCompleted)
                .GroupBy(t => t.UserId)
                .ToList();

            foreach (var group in activeTasksGrouped)
            {
                var userId = group.Key;
                var tasks = group.ToList();

                // Ищем Email этого пользователя в локальной БД
                var userEmail = await _db.Users
                    .Where(u => u.Id == userId)
                    .Select(u => u.Email)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(userEmail)) continue;

                // Формируем красивое HTML письмо со списком задач
                var emailBody = new StringBuilder();
                emailBody.AppendLine("<h2>Доброе утро! Твой список невыполненных задач на сегодня:</h2>");
                emailBody.AppendLine("<ul style='font-family: Arial, sans-serif;'>");
                foreach (var task in tasks)
                {
                    emailBody.AppendLine($"<li style='margin-bottom: 8px;'>📌 <b>{task.Title}</b></li>");
                }
                emailBody.AppendLine("</ul>");
                emailBody.AppendLine("<p>Удачи в выполнении!</p>");

                // Отправляем
                await _emailSender.SendEmailAsync(userEmail, "Твой список задач на сегодня", emailBody.ToString());
            }
        }
    }
}
