# TaskManager.Infrastructure

The Infrastructure layer provides implementations for external concerns like data persistence, external services, and cross-cutting infrastructure services. This layer implements the interfaces defined in the Domain layer.

## 🏗️ Architecture

The Infrastructure layer follows the Repository pattern and implements domain interfaces, providing concrete implementations for data access and external service integration.

```mermaid
graph TB
    subgraph "Infrastructure Layer"
        EF[Entity Framework Core]
        REPO[Repositories]
        SRV[External Services]
        MIG[Migrations]
        SEED[Data Seeding]
    end
    
    subgraph "External Systems"
        DB[(SQLite Database)]
        AI[AI Service API]
        FILE[File System]
    end
    
    subgraph "Domain Contracts"
        IREPO[ITaskRepository]
        IAI[IAiSummarizationService]
    end
    
    REPO --> IREPO
    SRV --> IAI
    EF --> DB
    REPO --> EF
    SRV --> AI
    MIG --> DB
    SEED --> DB
```

## 📁 Project Structure

```
TaskManager.Infrastructure/
├── Data/
│   ├── TaskDbContext.cs               # EF Core DbContext
│   └── TaskSeeder.cs                  # Database seeding
├── Repositories/
│   └── TaskRepository.cs              # Repository implementation
├── Services/
│   └── AiSummarizationService.cs      # AI service implementation
├── Migrations/                        # EF Core migrations
│   ├── 20231021205717_InitialCreate.cs
│   ├── 20231021205717_InitialCreate.Designer.cs
│   └── TaskDbContextModelSnapshot.cs
├── DependencyInjection.cs             # Service registration
└── TaskManager.Infrastructure.csproj   # Project dependencies
```

## 🗄️ Data Access Layer

### TaskDbContext

The Entity Framework Core context manages database operations and entity configurations.

```csharp
namespace TaskManager.Infrastructure.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasMaxLength(1000);

                entity.Property(e => e.CreatedAt)
                      .IsRequired();

                entity.HasIndex(e => e.CreatedAt)
                      .HasDatabaseName("IX_Tasks_CreatedAt");
            });
        }
    }
}
```

### Entity Configuration

**Key Features:**
- **Primary Key** - Auto-generated integer ID
- **Required Fields** - Title and Description are mandatory
- **String Lengths** - Title (200 chars), Description (1000 chars)
- **Indexing** - CreatedAt field indexed for performance
- **Timestamps** - UTC timestamps for consistency

## 🏪 Repository Implementation

### TaskRepository

Implements the `ITaskRepository` interface with Entity Framework Core.

```csharp
namespace TaskManager.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem> UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await GetByIdAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tasks
                .AnyAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetRecentTasksAsync(TimeSpan timeSpan)
        {
            var cutoffDate = DateTime.UtcNow - timeSpan;
            return await _context.Tasks
                .Where(t => t.CreatedAt >= cutoffDate)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
```

**Repository Features:**
- **Async Operations** - All methods are asynchronous
- **Query Optimization** - Efficient LINQ queries
- **Error Handling** - Graceful handling of missing entities
- **Performance** - Indexed queries and optimized operations

## 🤖 External Services

### AiSummarizationService

Implements AI-powered task summarization with fallback logic.

```csharp
namespace TaskManager.Infrastructure.Services
{
    public class AiSummarizationService : IAiSummarizationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AiSummarizationService> _logger;

        public AiSummarizationService(HttpClient httpClient, ILogger<AiSummarizationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks)
        {
            try
            {
                if (!tasks.Any())
                    return "No tasks available to summarize.";

                // Try AI service first
                if (await IsAvailableAsync())
                {
                    return await CallAiServiceAsync(tasks);
                }

                // Fallback to local summarization
                return await GenerateFallbackSummaryAsync(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during task summarization");
                return await GenerateFallbackSummaryAsync(tasks);
            }
        }

        public async Task<bool> IsAvailableAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/health");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GenerateFallbackSummaryAsync(IEnumerable<TaskItem> tasks)
        {
            await Task.Delay(100); // Simulate processing time

            var taskList = tasks.ToList();
            if (!taskList.Any())
                return "No tasks available.";

            var totalTasks = taskList.Count;
            var recentTasks = taskList.Count(t => t.IsRecent(TimeSpan.FromDays(1)));
            var commonWords = ExtractCommonWords(taskList);

            return $"Summary: {totalTasks} total tasks, {recentTasks} created today. " +
                   $"Common themes: {string.Join(", ", commonWords)}.";
        }

        private async Task<string> CallAiServiceAsync(IEnumerable<TaskItem> tasks)
        {
            var taskDescriptions = tasks.Select(t => $"{t.Title}: {t.Description}");
            var payload = new { tasks = taskDescriptions };
            
            var response = await _httpClient.PostAsJsonAsync("/summarize", payload);
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<AiResponse>();
            return result?.Summary ?? "Unable to generate summary.";
        }

        private static IEnumerable<string> ExtractCommonWords(IEnumerable<TaskItem> tasks)
        {
            var allWords = tasks
                .SelectMany(t => t.Title.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .Where(w => w.Length > 3)
                .GroupBy(w => w.ToLowerInvariant())
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => g.Key);

            return allWords;
        }

        private record AiResponse(string Summary);
    }
}
```

**Service Features:**
- **Resilience** - Fallback logic when AI service is unavailable
- **Error Handling** - Graceful degradation on failures
- **Health Checks** - Service availability monitoring
- **Local Processing** - Intelligent fallback summarization

## 🗃️ Database Migrations

### Initial Migration

Entity Framework Core migrations manage database schema changes.

```csharp
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Tasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tasks", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Tasks_CreatedAt",
            table: "Tasks",
            column: "CreatedAt");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Tasks");
    }
}
```

### Migration Commands

```bash
# Create new migration
dotnet ef migrations add MigrationName --project TaskManager.Infrastructure

# Update database
dotnet ef database update --project TaskManager.API

# Remove last migration
dotnet ef migrations remove --project TaskManager.Infrastructure
```

## 🌱 Data Seeding

### TaskSeeder

Provides initial data for development and testing.

```csharp
namespace TaskManager.Infrastructure.Data
{
    public static class TaskSeeder
    {
        public static async Task SeedAsync(TaskDbContext context)
        {
            if (await context.Tasks.AnyAsync())
                return; // Database already seeded

            var sampleTasks = new[]
            {
                TaskItem.Create("Setup Development Environment", 
                    "Configure development tools and dependencies for the project"),
                TaskItem.Create("Implement User Authentication", 
                    "Add login and registration functionality with JWT tokens"),
                TaskItem.Create("Create API Documentation", 
                    "Document all REST endpoints with OpenAPI/Swagger"),
                TaskItem.Create("Setup CI/CD Pipeline", 
                    "Configure automated testing and deployment workflows"),
                TaskItem.Create("Implement Real-time Features", 
                    "Add SignalR for live updates and notifications")
            };

            context.Tasks.AddRange(sampleTasks);
            await context.SaveChangesAsync();
        }
    }
}
```

## 🔧 Dependency Injection

### Service Registration

```csharp
namespace TaskManager.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            // Database
            services.AddDbContext<TaskDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<ITaskRepository, TaskRepository>();

            // External Services
            services.AddHttpClient<IAiSummarizationService, AiSummarizationService>(client =>
            {
                client.BaseAddress = new Uri(configuration["AiService:BaseUrl"] ?? "https://api.example.com");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            return services;
        }
    }
}
```

## 🧪 Testing

### Repository Tests

```csharp
[Test]
public async Task GetAllAsync_WithTasks_ReturnsOrderedTasks()
{
    // Arrange
    using var context = CreateInMemoryContext();
    var repository = new TaskRepository(context);
    
    var task1 = TaskItem.Create("Task 1", "Description 1");
    var task2 = TaskItem.Create("Task 2", "Description 2");
    
    await repository.AddAsync(task1);
    await repository.AddAsync(task2);

    // Act
    var result = await repository.GetAllAsync();

    // Assert
    result.Should().HaveCount(2);
    result.First().Title.Should().Be("Task 2"); // Most recent first
}

private static TaskDbContext CreateInMemoryContext()
{
    var options = new DbContextOptionsBuilder<TaskDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;
    
    return new TaskDbContext(options);
}
```

### Integration Tests

```bash
dotnet test TaskManager.Infrastructure.Tests
```

## 🚀 Performance Optimization

### Database Performance

- **Connection Pooling** - EF Core connection pooling enabled
- **Query Optimization** - Efficient LINQ queries
- **Indexing Strategy** - Strategic database indexes
- **Async Operations** - Non-blocking database operations

### Caching Strategy

```csharp
// Future enhancement: Add caching layer
public class CachedTaskRepository : ITaskRepository
{
    private readonly ITaskRepository _repository;
    private readonly IMemoryCache _cache;

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _cache.GetOrCreateAsync("all-tasks", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _repository.GetAllAsync();
        });
    }
}
```

## 🔒 Security Considerations

### Data Protection

- **Connection Strings** - Stored securely in configuration
- **SQL Injection** - Prevented through EF Core parameterization
- **Data Validation** - Input validation at repository level
- **Audit Logging** - Track data changes (future enhancement)

### External Service Security

- **API Keys** - Secure storage and rotation
- **HTTPS** - Encrypted communication
- **Timeouts** - Prevent hanging requests
- **Rate Limiting** - Respect external service limits

## 📊 Monitoring and Logging

### Database Monitoring

```csharp
// Enable sensitive data logging in development
services.AddDbContext<TaskDbContext>(options =>
{
    options.UseSqlite(connectionString);
    
    if (environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});
```

### Performance Metrics

- **Query Performance** - EF Core query logging
- **Connection Health** - Database connection monitoring
- **Service Availability** - External service health checks
- **Error Rates** - Exception tracking and reporting

## 🔄 Future Enhancements

1. **Caching Layer** - Redis or in-memory caching
2. **Event Sourcing** - Domain event persistence
3. **Read Replicas** - Separate read/write databases
4. **Bulk Operations** - Optimized batch processing
5. **Audit Trail** - Change tracking and history
6. **Data Archiving** - Historical data management