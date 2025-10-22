using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Hubs;
using TaskManager.API.Middleware;
using TaskManager.Application;
using TaskManager.Application.Tasks.Commands;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Application.Tasks.Queries;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure;
using TaskManager.Infrastructure.Configuration;
using TaskManager.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TaskManager API",
        Version = "v1",
        Description = "A real-time task management API with AI-powered summarization capabilities",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "TaskManager API",
            Email = "support@taskmanager.com"
        }
    });
    
    // Add XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // In development, allow any localhost port
            policy.SetIsOriginAllowed(origin => 
                Uri.TryCreate(origin, UriKind.Absolute, out var uri) && 
                (uri.Host == "localhost" || uri.Host == "127.0.0.1"))
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Required for SignalR
        }
        else
        {
            // In production, specify exact origins
            policy.WithOrigins("https://yourdomain.com")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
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
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskManager API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "TaskManager API - Swagger UI";
    });
}

// Enable static files for serving Scalar documentation
app.UseStaticFiles();

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowFrontend");

// Map SignalR hub
app.MapHub<TaskHub>("/taskHub");

// API Documentation routes
app.MapGet("/", () => Results.Redirect("/docs"))
    .WithName("Root")
    .ExcludeFromDescription();

app.MapGet("/docs", async (IWebHostEnvironment env) =>
{
    var webRootPath = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
    var filePath = Path.Combine(webRootPath, "scalar.html");
    
    if (File.Exists(filePath))
    {
        var content = await File.ReadAllTextAsync(filePath);
        return Results.Content(content, "text/html");
    }
    
    // Fallback: try from content root
    var fallbackPath = Path.Combine(env.ContentRootPath, "wwwroot", "scalar.html");
    if (File.Exists(fallbackPath))
    {
        var content = await File.ReadAllTextAsync(fallbackPath);
        return Results.Content(content, "text/html");
    }
    
    return Results.NotFound($"Scalar documentation not found. Tried: {filePath}, {fallbackPath}");
})
.WithName("ApiDocumentation")
.WithSummary("API Documentation")
.WithDescription("Interactive API documentation powered by Scalar")
.ExcludeFromDescription();

// API Endpoints
app.MapGet("/api/tasks", async (IMediator mediator) =>
{
    var tasks = await mediator.Send(new GetAllTasksQuery());
    return Results.Ok(tasks);
})
.WithName("GetAllTasks")
.WithSummary("Get all tasks")
.WithDescription("Retrieves all tasks from the system")
.WithTags("Tasks")
.Produces<IEnumerable<TaskDto>>(200)
.Produces(500);

app.MapPost("/api/tasks", async (CreateTaskDto dto, IMediator mediator, IHubContext<TaskHub> hubContext) =>
{
    var command = new CreateTaskCommand(dto.Title, dto.Description);
    var task = await mediator.Send(command);
    
    // Broadcast the new task to all connected clients
    await hubContext.Clients.Group("TaskUpdates").SendAsync("TaskAdded", task);
    
    return Results.Created($"/api/tasks/{task.Id}", task);
})
.WithName("CreateTask")
.WithSummary("Create a new task")
.WithDescription("Creates a new task and broadcasts it to all connected clients via SignalR")
.WithTags("Tasks")
.Accepts<CreateTaskDto>("application/json")
.Produces<TaskDto>(201)
.Produces(400)
.Produces(500);

app.MapPut("/api/tasks/{id}/complete", async (int id, IMediator mediator, IHubContext<TaskHub> hubContext) =>
{
    try
    {
        var command = new CompleteTaskCommand(id);
        var completedTask = await mediator.Send(command);
        
        // Broadcast the task completion to all connected clients
        await hubContext.Clients.Group("TaskUpdates").SendAsync("TaskCompleted", completedTask);
        await hubContext.Clients.Group("CompletedTasks").SendAsync("TaskCompleted", completedTask);
        
        return Results.Ok(completedTask);
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
    {
        return Results.NotFound(new { Error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
})
.WithName("CompleteTask")
.WithSummary("Mark a task as completed")
.WithDescription("Marks a specific task as completed and broadcasts the completion event to all connected clients via SignalR")
.WithTags("Tasks")
.Produces<TaskDto>(200)
.Produces(400)
.Produces(404)
.Produces(500);

app.MapGet("/api/tasks/completed", async (DateTime? fromDate, DateTime? toDate, IMediator mediator) =>
{
    try
    {
        var query = new GetCompletedTasksQuery(fromDate, toDate);
        var completedTasks = await mediator.Send(query);
        return Results.Ok(completedTasks);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
})
.WithName("GetCompletedTasks")
.WithSummary("Get completed tasks")
.WithDescription("Retrieves completed tasks with optional date filtering. Use fromDate and toDate query parameters to filter by completion date range.")
.WithTags("Tasks")
.Produces<IEnumerable<TaskDto>>(200)
.Produces(400)
.Produces(500);

app.MapPost("/api/tasks/summarize", async (IMediator mediator) =>
{
    var summary = await mediator.Send(new SummarizeTasksCommand());
    return Results.Ok(new { Summary = summary });
})
.WithName("SummarizeTasks")
.WithSummary("Generate AI summary of tasks")
.WithDescription("Uses OpenAI to generate an intelligent summary of all tasks, identifying patterns and priorities")
.WithTags("AI", "Tasks")
.Produces<object>(200, "application/json")
.Produces(400)
.Produces(500);

app.MapGet("/api/health", async (TaskDbContext dbContext, IAiSummarizationService aiService) =>
{
    var dbHealth = await CheckDatabaseHealth(dbContext);
    var aiHealth = await CheckAiServiceHealth(aiService);
    
    var health = new
    {
        Status = "Healthy",
        Timestamp = DateTime.UtcNow,
        Services = new
        {
            Database = dbHealth,
            AI = aiHealth
        }
    };
    
    var isHealthy = (bool)((dynamic)dbHealth).IsHealthy && (bool)((dynamic)aiHealth).IsHealthy;
    return isHealthy ? Results.Ok(health) : Results.Problem("One or more services are unhealthy", statusCode: 503);
})
.WithName("CheckHealth")
.WithSummary("Check overall system health")
.WithDescription("Verifies the health of all system components including database and AI service")
.WithTags("Health")
.Produces<object>(200)
.Produces<object>(503);

app.MapGet("/api/health/ai", async (IAiSummarizationService aiService) =>
{
    var healthStatus = await aiService.GetHealthStatusAsync();
    return healthStatus.IsHealthy 
        ? Results.Ok(new { Status = "Healthy", Provider = healthStatus.Provider, Message = "AI service is operational" })
        : Results.Problem(healthStatus.ErrorMessage ?? "AI service is unhealthy", statusCode: 503);
})
.WithName("CheckAiHealth")
.WithSummary("Check AI service health")
.WithDescription("Verifies that the AI service (OpenAI) is available and properly configured")
.WithTags("Health", "AI")
.Produces<object>(200)
.Produces<object>(503);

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

// Health check helper methods
static async Task<object> CheckDatabaseHealth(TaskDbContext dbContext)
{
    try
    {
        await dbContext.Database.CanConnectAsync();
        var taskCount = await dbContext.Tasks.CountAsync();
        return new { IsHealthy = true, Message = "Database connection successful", TaskCount = taskCount };
    }
    catch (Exception ex)
    {
        return new { IsHealthy = false, Message = $"Database connection failed: {ex.Message}" };
    }
}

static async Task<object> CheckAiServiceHealth(IAiSummarizationService aiService)
{
    try
    {
        var healthStatus = await aiService.GetHealthStatusAsync();
        return new { 
            IsHealthy = healthStatus.IsHealthy, 
            Provider = healthStatus.Provider,
            Message = healthStatus.IsHealthy ? "AI service is operational" : healthStatus.ErrorMessage 
        };
    }
    catch (Exception ex)
    {
        return new { IsHealthy = false, Provider = "AI", Message = $"AI service check failed: {ex.Message}" };
    }
}

// Make the Program class accessible for testing
public partial class Program { }
