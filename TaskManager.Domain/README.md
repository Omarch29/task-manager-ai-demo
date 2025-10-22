# TaskManager.Domain

The Domain layer contains the core business logic, entities, and domain interfaces. This layer is the heart of the application and is independent of external concerns like databases or UI frameworks.

## 🏗️ Domain-Driven Design

This layer follows Domain-Driven Design (DDD) principles, focusing on the business domain and its rules. It contains no dependencies on external frameworks or infrastructure concerns.

```mermaid
graph TB
    subgraph "Domain Layer"
        ENT[Entities]
        INT[Interfaces]
        SRV[Domain Services]
        VAL[Value Objects]
        AGG[Aggregates]
    end
    
    subgraph "Core Concepts"
        BUS[Business Rules]
        INV[Invariants]
        POL[Domain Policies]
    end
    
    ENT --> BUS
    SRV --> POL
    VAL --> INV
    AGG --> ENT
```

## 📁 Project Structure

```
TaskManager.Domain/
├── Entities/
│   └── TaskItem.cs                    # Core domain entity
├── Interfaces/
│   ├── ITaskRepository.cs             # Repository contract
│   └── IAiSummarizationService.cs     # AI service contract
└── TaskManager.Domain.csproj          # Project file (no external dependencies)
```

## 🏛️ Domain Entities

### TaskItem Entity

The `TaskItem` is the core domain entity representing a task in the system.

```csharp
namespace TaskManager.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        // Private constructor to enforce factory method usage
        private TaskItem() { }

        // Factory method for creating new tasks
        public static TaskItem Create(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));
            
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty", nameof(description));

            return new TaskItem
            {
                Title = title.Trim(),
                Description = description.Trim(),
                CreatedAt = DateTime.UtcNow
            };
        }

        // Business logic methods
        public void UpdateTitle(string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new ArgumentException("Title cannot be empty", nameof(newTitle));
            
            Title = newTitle.Trim();
        }

        public void UpdateDescription(string newDescription)
        {
            if (string.IsNullOrWhiteSpace(newDescription))
                throw new ArgumentException("Description cannot be empty", nameof(newDescription));
            
            Description = newDescription.Trim();
        }

        public bool IsRecent(TimeSpan timeSpan)
        {
            return DateTime.UtcNow - CreatedAt <= timeSpan;
        }
    }
}
```

### Entity Design Principles

1. **Encapsulation** - Private setters protect entity state
2. **Factory Methods** - `Create()` method ensures valid entity creation
3. **Business Rules** - Validation logic embedded in the entity
4. **Immutability** - Entities are created in valid state and modified through methods
5. **Domain Logic** - Business operations like `IsRecent()` belong to the entity

## 🔌 Domain Interfaces

Domain interfaces define contracts that must be implemented by the infrastructure layer.

### ITaskRepository

```csharp
namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
        Task<TaskItem> UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<TaskItem>> GetRecentTasksAsync(TimeSpan timeSpan);
    }
}
```

**Repository Responsibilities:**
- Data persistence and retrieval
- Query optimization
- Transaction management
- Data consistency

### IAiSummarizationService

```csharp
namespace TaskManager.Domain.Interfaces
{
    public interface IAiSummarizationService
    {
        Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks);
        Task<bool> IsAvailableAsync();
        Task<string> GenerateFallbackSummaryAsync(IEnumerable<TaskItem> tasks);
    }
}
```

**AI Service Responsibilities:**
- External AI API integration
- Fallback logic implementation
- Error handling and resilience
- Service availability checking

## 🎯 Domain Rules and Invariants

### Business Rules

1. **Task Creation Rules**
   - Title must not be empty or whitespace
   - Description must not be empty or whitespace
   - CreatedAt is automatically set to UTC time

2. **Task Modification Rules**
   - Title and description can be updated
   - CreatedAt cannot be modified after creation
   - All updates must maintain data validity

3. **Data Integrity Rules**
   - Tasks must have unique identifiers
   - All string fields are trimmed of whitespace
   - Timestamps are stored in UTC

### Domain Invariants

```csharp
public class TaskItem
{
    // Invariant: Title is never null or empty
    private void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
    }

    // Invariant: Description is never null or empty
    private void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty", nameof(description));
    }
}
```

## 🔄 Domain Services

Domain services contain business logic that doesn't naturally fit within a single entity.

```csharp
namespace TaskManager.Domain.Services
{
    public interface ITaskDomainService
    {
        bool CanTasksBeGrouped(IEnumerable<TaskItem> tasks);
        string GenerateTaskSummary(IEnumerable<TaskItem> tasks);
        TaskItem MergeTasks(TaskItem primary, TaskItem secondary);
    }
}
```

## 🧪 Testing Domain Logic

### Unit Testing Entities

```csharp
[Test]
public void Create_ValidInputs_CreatesTaskItem()
{
    // Arrange
    var title = "Test Task";
    var description = "Test Description";

    // Act
    var task = TaskItem.Create(title, description);

    // Assert
    task.Title.Should().Be(title);
    task.Description.Should().Be(description);
    task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
}

[Test]
public void Create_EmptyTitle_ThrowsArgumentException()
{
    // Arrange
    var title = "";
    var description = "Test Description";

    // Act & Assert
    var action = () => TaskItem.Create(title, description);
    action.Should().Throw<ArgumentException>()
          .WithMessage("Title cannot be empty*");
}
```

### Testing Business Rules

```csharp
[Test]
public void IsRecent_TaskCreatedMinutesAgo_ReturnsTrue()
{
    // Arrange
    var task = TaskItem.Create("Test", "Description");
    var timeSpan = TimeSpan.FromHours(1);

    // Act
    var isRecent = task.IsRecent(timeSpan);

    // Assert
    isRecent.Should().BeTrue();
}
```

## 🏗️ Domain Architecture Patterns

### Aggregate Pattern

```csharp
// Future enhancement: Task aggregates for complex operations
public class TaskAggregate
{
    private readonly List<TaskItem> _tasks = new();
    
    public IReadOnlyList<TaskItem> Tasks => _tasks.AsReadOnly();
    
    public void AddTask(TaskItem task)
    {
        // Aggregate business rules
        _tasks.Add(task);
    }
}
```

### Value Objects

```csharp
// Future enhancement: Value objects for complex properties
public record TaskPriority
{
    public static readonly TaskPriority Low = new(1, "Low");
    public static readonly TaskPriority Medium = new(2, "Medium");
    public static readonly TaskPriority High = new(3, "High");
    
    public int Value { get; }
    public string Name { get; }
    
    private TaskPriority(int value, string name)
    {
        Value = value;
        Name = name;
    }
}
```

## 🔒 Domain Security

### Input Validation

All domain entities validate their inputs:

```csharp
public static TaskItem Create(string title, string description)
{
    // Validation at domain level
    ValidateTitle(title);
    ValidateDescription(description);
    
    return new TaskItem
    {
        Title = SanitizeInput(title),
        Description = SanitizeInput(description),
        CreatedAt = DateTime.UtcNow
    };
}

private static string SanitizeInput(string input)
{
    return input?.Trim() ?? string.Empty;
}
```

## 📊 Performance Considerations

### Entity Design

- **Lazy Loading** - Entities don't load related data automatically
- **Immutable State** - Reduces complexity and improves thread safety
- **Value Types** - Use value objects for better performance
- **Memory Efficiency** - Minimal object allocation in entity operations

### Repository Patterns

- **Async Operations** - All repository methods are asynchronous
- **Batch Operations** - Support for bulk operations when needed
- **Query Optimization** - Repository contracts allow for optimized queries

## 🔄 Extension Points

The domain layer is designed for future enhancements:

1. **Domain Events** - Add event sourcing capabilities
2. **Specifications** - Complex query specifications
3. **Value Objects** - Rich domain value types
4. **Aggregates** - Complex business transaction boundaries
5. **Domain Services** - Cross-entity business logic

## 📝 Best Practices

1. **Pure Domain Logic** - No external dependencies
2. **Rich Domain Model** - Behavior-rich entities
3. **Ubiquitous Language** - Domain terminology throughout
4. **Encapsulation** - Protect entity invariants
5. **Factory Methods** - Controlled entity creation
6. **Immutability** - Prefer immutable operations
7. **Testability** - Easy to unit test domain logic

## 🚀 Future Enhancements

- **Domain Events** for decoupled communication
- **Specifications Pattern** for complex queries
- **Value Objects** for type safety
- **Aggregate Roots** for transaction boundaries
- **Domain Services** for cross-entity operations