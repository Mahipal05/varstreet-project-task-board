using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;
using TaskBoard.Api.Data;
using TaskBoard.Api.Middleware;
using TaskBoard.Api.Services.Implementations;
using TaskBoard.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => string.IsNullOrWhiteSpace(entry.Key)
                    ? "request"
                    : char.ToLowerInvariant(entry.Key[0]) + entry.Key[1..],
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? "The value is invalid." : error.ErrorMessage)
                    .ToArray());

        return new BadRequestObjectResult(new ApiErrorResponse("Validation failed.", errors));
    };
});

var databaseFileName = builder.Configuration.GetConnectionString("TaskBoardDatabase") ?? "taskboard.db";
var databaseDirectory = ResolveDatabaseDirectory(builder.Environment);
var databaseFilePath = Path.Combine(databaseDirectory, databaseFileName);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={databaseFilePath}"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseCors();
app.UseAuthorization();
app.MapGet("/", () => Results.Ok(new
{
    message = "TaskBoard API is running.",
    dashboard = "/api/dashboard",
    projects = "/api/projects"
}));
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
    await SeedData.InitializeAsync(dbContext);
}

app.Run();

static string ResolveDatabaseDirectory(IHostEnvironment environment)
{
    var candidates = new[]
    {
        Path.Combine(Path.GetTempPath(), "VarStreetTaskBoard"),
        Path.Combine(environment.ContentRootPath, "App_Data")
    };

    foreach (var candidate in candidates)
    {
        try
        {
            Directory.CreateDirectory(candidate);
            return candidate;
        }
        catch
        {
            // Try the next safe file-system location.
        }
    }

    throw new InvalidOperationException("Unable to create a writable directory for the SQLite database.");
}
