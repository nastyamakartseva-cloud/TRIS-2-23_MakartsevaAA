using backend.Data;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Подключение PostgreSQL через EF Core
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Строка подключения Default не найдена.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Регистрация сервисов
builder.Services.AddControllers();
builder.Services.AddScoped<IPrintOrderService, PrintOrderService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Настройка Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Проверка работоспособности приложения
app.MapGet("/health", () =>
{
    return Results.Ok(new { status = "ok" });
});

// Информация о приложении
app.MapGet("/info", () =>
{
    return Results.Ok(new
    {
        application = "Принт-Сервис",
        environment = app.Environment.EnvironmentName,
        version = "ЛР10"
    });
});

app.Run();
