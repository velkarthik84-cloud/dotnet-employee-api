// Program.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using EmployeeApi.Data;
using EmployeeApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Database Connection ────────────────────
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

// ── Services ───────────────────────────────
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// ── Controllers ────────────────────────────
builder.Services.AddControllers();

// ── Swagger ────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Employee Directory API",
        Version     = "v1",
        Description = "REST API for managing employee directory"
    });
});

// ── CORS ───────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ── Rate Limiting ──────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter(
        "create-employee", limiter =>
    {
        limiter.Window            = TimeSpan.FromMinutes(1);
        limiter.PermitLimit       = 20;
        limiter.QueueProcessingOrder =
            QueueProcessingOrder.OldestFirst;
        limiter.QueueLimit        = 0;
    });

    options.RejectionStatusCode = 429;
});

var app = builder.Build();

// ── Auto Run Migrations ────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ── Middleware ─────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json",
        "Employee Directory API v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();

// ── Root endpoint ──────────────────────────
app.MapGet("/", () => new
{
    success = true,
    message = "Welcome to Employee Directory API",
    docs    = "Visit /swagger for Swagger UI"
});

app.Run();