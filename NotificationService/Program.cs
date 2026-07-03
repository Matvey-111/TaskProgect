using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.Consumers;
using NotificationService.Data;
using NotificationService.Interfaces;
using NotificationService.Services;
using RabbitMQ.Client;

using Quartz;

using NotificationService.Jobs;
using System.Text;

/*

var factory = new ConnectionFactory
{
    HostName = "127.0.0.1",
    Port = 5672,
    UserName = "guest",
    Password = "guest"
};


using var connection = await factory.CreateConnectionAsync();


using var channel = await connection.CreateChannelAsync();

Console.WriteLine("Успешно подключено к RabbitMQ 4!");


string queueName = "hello";
string message = "Привет, мир!";
var body = Encoding.UTF8.GetBytes(message);


await channel.QueueDeclareAsync(queue: queueName,
                     durable: true,       
                     exclusive: false,
                     autoDelete: false,
                     arguments: null);

await channel.BasicPublishAsync(exchange: string.Empty,
                     routingKey: queueName,
                     body: body);



*/

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseNpgsql("Host=localhost;Port=5432;Database=ToDoApp;Username=postgres;Password=0929"));

// 2. Регистрация почтового сервиса
builder.Services.AddTransient<IEmailSender, EmailConsoleService>();

// 3. Настройка MassTransit и RabbitMQ
builder.Services.AddMassTransit(x =>
{
    // Регистрируем потребителей событий репликации данных
    x.AddConsumer<UserRegisteredConsumer>();
    x.AddConsumer<TaskEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        // Укажите адрес вашего RabbitMQ (локальный или в Docker)
        cfg.Host("localhost", "/", h =>
        {
            
            h.Username("guest");
            h.Password("guest");
        });

        // Автоматически создает очереди на основе зарегистрированных Consumers
        cfg.ConfigureEndpoints(context);
    });
});

// 4. Настройка Quartz.NET (Планировщик)
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("DailyEmailJob");
    q.AddJob<DailyEmailJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("DailyEmailTrigger")
        // Запуск каждый день в 08:00 утра. 
        // Если хотите протестировать прямо сейчас (каждую минуту) — используйте: "0 0/1 * 1/1 * ? *"
        .WithCronSchedule("0 0 8 * * ?"));
});

// Включаем фоновую службу Quartz хостинга
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var host = builder.Build();

// Автоматическое применение миграций при старте сервиса (опционально)
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    await db.Database.MigrateAsync();
}

await host.RunAsync();