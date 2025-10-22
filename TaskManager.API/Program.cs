using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Hubs;
using TaskManager.API.Middleware;
using TaskManager.Application;
using TaskManager.Application.Tasks.Commands;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Application.Tasks.Queries;
using TaskManager.Infrastructure;
using TaskManager.Infrastructure.Configuration;
using TaskManager.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173") // Common React dev ports
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Required for SignalR
    });
});

// Add SignalR
builder.Services.AddSignalR();

// Add AI Service configuration
builder.Services.Configure<AiServiceOptions>(
    builder.Configuration.GetSection(AiServiceOptions.SectionName));

// Add configuration validation
builder.Services.AddSingleton<Microsoft.Extensions.Options.IValidateOptions<AiServiceOptions>, 
    AiServiceConfigurationValidator>();

// Add Application and Infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowFrontend");

// Map SignalR hub
app.MapHub<TaskHub>("/taskHub");

// API Endpoints
app.MapGet("/api/tasks", async (IMediator mediator) =>
{
    var tasks = await mediator.Send(new GetAllTasksQuery());
    return Results.Ok(tasks);
})
.WithName("GetAllTasks");

app.MapPost("/api/tasks", async (CreateTaskDto dto, IMediator mediator, IHubContext<TaskHub> hubContext) =>
{
    var command = new CreateTaskCommand(dto.Title, dto.Description);
    var task = await mediator.Send(command);
    
    // Broadcast the new task to all connected clients
    await hubContext.Clients.Group("TaskUpdates").SendAsync("TaskAdded", task);
    
    return Results.Created($"/api/tasks/{task.Id}", task);
})
.WithName("CreateTask");

app.MapPost("/api/tasks/summarize", async (IMediator mediator) =>
{
    var summary = await mediator.Send(new SummarizeTasksCommand());
    return Results.Ok(new { Summary = summary });
})
.WithName("SummarizeTasks");

// Initialize database with migrations and seeding (skip in test environment)
if (!app.Environment.IsEnvironment("Testing"))
{
    await InitializeDatabaseAsync(app);
}

// Validate AI service configuration
await app.ValidateAiServiceConfigurationAsync();

app.Run();

// Database initialization method
static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    
    try
    {
        var context = services.GetRequiredService<TaskDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();
        
        logger.LogInformation("Applying database migrations...");
        
        // Apply any pending migrations
        await context.Database.MigrateAsync();
        
        logger.LogInformation("Database migrations applied successfully");
        
        // Seed the database if it's empty
        await SeedDatabaseAsync(context, logger);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing the database");
        
        // In development, we might want to continue despite database errors
        // In production, you might want to throw to prevent startup
        if (app.Environment.IsProduction())
        {
            throw;
        }
    }
}

// Database seeding method
static async Task SeedDatabaseAsync(TaskDbContext context, ILogger logger)
{
    await TaskSeeder.SeedAsync(context, logger);
}

// Make the Program class accessible for testing
public partial class Program { }
