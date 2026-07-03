using UserService.Data;
using UserService.Interfaces;
using UserService.Repository;
using UserService.Servises;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using UserService.Endpoints;
using UserService.DTOs;
using UserService;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();




builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins("https://localhost:7172") // URL вашего Ocelot-шлюза
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()); // Без этого куки заблокируются браузером!
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(nameof(JwtOptions)));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHash>();
builder.Services.AddScoped<IJwtProvider, JwrProvider>();
builder.Services.AddScoped<UserService.Servises.UserService>();


builder.Services.AddApiAuthentication(builder.Configuration, jwtOptions: builder.Services.BuildServiceProvider().GetRequiredService<IOptions<JwtOptions>>()); // если есть перегрузка

builder.Services.AddAutoMapper(cfg => { }, typeof(UserProfile));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(policy => policy
    .WithOrigins("https://localhost:7172") // URL вашего Ocelot-шлюза
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials());

app.UseHttpsRedirection();

app.MapUserEndpoint();

app.UseAuthentication();

app.UseAuthorization();

app.UseAuthorization();

app.MapControllers();

app.Run();
