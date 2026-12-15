using Microsoft.EntityFrameworkCore;
using ServiceApi.Data;
using ServiceApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Services.AnyAsync())
    {
        db.Services.AddRange(
            new Service { Name = "Payment API", Description = "Payment processing", Environment = "Production", Version = "1.2.0" },
            new Service { Name = "Authentication API", Description = "User authentication", Environment = "Production", Version = "2.1.0" },
            new Service { Name = "Notification API", Description = "Email and notifications", Environment = "Development", Status = "Degraded" },
            new Service { Name = "Inventory API", Description = "Inventory management", Environment = "Staging", Status = "Down" }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();
