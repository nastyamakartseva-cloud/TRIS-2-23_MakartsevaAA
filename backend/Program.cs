using backend.Services;
var builder = WebApplication.CreateBuilder(args);

// Регистрация сервисов
builder.Services.AddControllers();
builder.Services.AddSingleton<IPrintOrderService, PrintOrderService>();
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
        version = "ЛР7"
    });
});

app.Run();
