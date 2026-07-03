using NotificationService.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Services
{
    public class EmailConsoleService : IEmailSender
    {
        private readonly ILogger<EmailConsoleService> _logger;

        public EmailConsoleService(ILogger<EmailConsoleService> logger) => _logger = logger;

        
        public Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            _logger.LogInformation($"\n---ОТПРАВЛЕНО ПИСЬМО---\nКому: {toEmail}\nТема: {subject}\nТекст:\n{htmlMessage}\n--------------------");
            return Task.CompletedTask;
        }
    }
}
