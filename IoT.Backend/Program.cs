using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var random = new Random();

app.MapGet("/temperature", () =>
{
    double temp = 20 + random.NextDouble() * 15; // 20-35°C
    return Results.Json(new { temperature = temp });
});

app.Run();
