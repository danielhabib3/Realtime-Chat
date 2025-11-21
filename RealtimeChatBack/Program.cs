using RealtimeChat.Hubs;
using RealtimeChat.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
// Register the in-memory users repository so ChatHub can be activated
builder.Services.AddSingleton<UsersRepository>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("AllowAngularApp");

app.MapHub<ChatHub>("/chatHub");

app.Run();
