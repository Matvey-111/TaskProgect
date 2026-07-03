using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TodoService.Data;
using TodoService.Interfaces;
using TodoService.Repository;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddOpenApi();

var secretKey = "SuperSecretKeyThatIsAtLeast32CharactersLong!!!";
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // 1. Говорим системе ОБЯЗАТЕЛЬНО проверять ключ подписи
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

        // 2. Отключаем проверку Issuer, так как в вашем токене его нет
        ValidateIssuer = false,

        // 3. Включаем проверку Audience (из вашего лога видно, что там "TodoService")
        ValidateAudience = true,
        ValidAudience = "TodoService",

        // 4. Проверка времени жизни токена
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    // Оставляем чтение из куки (если вы отправляете через Cookies в Insomnia)
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.TryGetValue("tasty-Cookies", out var token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllers();




app.Run();
