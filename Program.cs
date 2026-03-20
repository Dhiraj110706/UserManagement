var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

// ✅ Use Middleware
app.UseMiddleware<LoggingMiddleware>();

app.MapControllers();

app.Run();