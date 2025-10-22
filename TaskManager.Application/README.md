# TaskManager.Application

The Application layer implements the CQRS (Command Query Responsibility Segregation) pattern using MediatR, containing all business logic, DTOs, and application services.

## 🏗️ Architecture

This layer orchestrates the flow between the API and Domain layers, implementing the CQRS pattern to separate read and write operations for better scalability and maintainability.

```mermaid
graph TB
    subgraph "Application Layer"
        CMD[Commands]
        QRY[Queries]
        HDL[Handlers]
        DTO[DTOs]
        VAL[Validators]
        MAP[Mappers]
        BEH[Behaviors]
    end
    
    subgraph "External Dependencies"
        DOM[Domain Layer]
        INF[Infrastructure Layer]
    end
    
    CMD --> HDL
    QRY --> HDL
    HDL --> DOM
    HDL --> INF
    VAL --> CMD
    MAP --> DTO
    BEH --> HDL
```

## 📁 Project Structure

```
TaskManager.Application/
├── Behaviors/
│   └── ValidationBehavior.cs          # MediatR pipeline behavior for validation
├── Tasks/
│   ├── Commands/
│   │   ├── CreateTaskCommand.cs       # Command for creating tasks
│   │   ├── CreateTaskCommandHandler.cs
│   │   ├── SummarizeTasksCommand.cs   # Command for AI summarization
│   │   └── SummarizeTasksCommandHandler.cs
│   ├── Queries/
│   │   ├── GetAllTasksQuery.cs        # Query for retrieving tasks
│   │   └── GetAllTasksQueryHandler.cs
│   ├── DTOs/
│   │   ├── TaskDto.cs                 # Data transfer objects
│   │   └── CreateTaskDto.cs
│   └── Validators/
│       └── CreateTaskCommandValidator.cs # FluentValidation rules
├── Mappings/
│   └── TaskMappingProfile.cs          # AutoMapper profiles
└── DependencyInjection.cs             # Service registration
```

## 🔄 CQRS Pattern Implementation

### Commands

Commands represent write operations that change the system state.

#### CreateTaskCommand
```csharp
public record CreateTaskCommand(string Title, string Description) : IRequest<TaskDto>;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public CreateTaskCommandHandler(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(request.Title, request.Description);
        var createdTask = await _repository.AddAsync(task);
        return _mapper.Map<TaskDto>(createdTask);
    }
}
```

#### SummarizeTasksCommand
```csharp
public record SummarizeTasksCommand : IRequest<string>;

public class SummarizeTasksCommandHandler : IRequestHandler<SummarizeTasksCommand, string>
{
    private readonly ITaskRepository _repository;
    private readonly IAiSummarizationService _aiService;

    public async Task<string> Handle(SummarizeTasksCommand request, CancellationToken cancellationToken)
    {
        var tasks = await _repository.GetAllAsync();
        return await _aiService.SummarizeTasksAsync(tasks);
    }
}
```

### Queries

Queries represent read operations that don't change system state.

#### GetAllTasksQuery
```csharp
public record GetAllTasksQuery : IRequest<IEnumerable<TaskDto>>;

public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskDto>>
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public async Task<IEnumerable<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<TaskDto>>(tasks);
    }
}
```

## 📦 Data Transfer Objects (DTOs)

DTOs define the contract between layers and external systems.

```csharp
// Output DTO
public record TaskDto(
    int Id,
    string Title,
    string Description,
    DateTime CreatedAt
);

// Input DTO
public record CreateTaskDto(
    string Title,
    string Description
);
```

## ✅ Validation

FluentValidation is used for input validation with custom validators.

```csharp
public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Task title is required")
            .MaximumLength(200)
            .WithMessage("Task title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Task description is required")
            .MaximumLength(1000)
            .WithMessage("Task description must not exceed 1000 characters");
    }
}
```

## 🗺️ Object Mapping

AutoMapper handles object-to-object mapping between entities and DTOs.

```csharp
public class TaskMappingProfile : Profile
{
    public TaskMappingProfile()
    {
        CreateMap<TaskItem, TaskDto>();
        CreateMap<CreateTaskDto, CreateTaskCommand>();
    }
}
```

## 🔄 Pipeline Behaviors

MediatR pipeline behaviors provide cross-cutting concerns.

### ValidationBehavior
```csharp
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            if (failures.Count != 0)
                throw new ValidationException(failures);
        }

        return await next();
    }
}
```

## 🔧 Dependency Injection

Service registration is centralized in the `DependencyInjection.cs` file.

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        return services;
    }
}
```

## 🧪 Testing

### Unit Tests

The application layer includes comprehensive unit tests for all handlers and validators.

```bash
dotnet test TaskManager.Application.Tests
```

**Test Structure:**
```
TaskManager.Application.Tests/
├── Tasks/
│   ├── Commands/
│   │   ├── CreateTaskCommandHandlerTests.cs
│   │   └── SummarizeTasksCommandHandlerTests.cs
│   ├── Queries/
│   │   └── GetAllTasksQueryHandlerTests.cs
│   └── Validators/
│       └── CreateTaskCommandValidatorTests.cs
└── Helpers/
    └── AutoMapperConfig.cs
```

### Example Test
```csharp
[Test]
public async Task Handle_ValidCommand_ReturnsTaskDto()
{
    // Arrange
    var command = new CreateTaskCommand("Test Task", "Test Description");
    var mockRepository = new Mock<ITaskRepository>();
    var mapper = AutoMapperConfig.CreateMapper();
    
    // Act
    var handler = new CreateTaskCommandHandler(mockRepository.Object, mapper);
    var result = await handler.Handle(command, CancellationToken.None);
    
    // Assert
    result.Should().NotBeNull();
    result.Title.Should().Be("Test Task");
}
```

## 🚀 Performance Considerations

- **Async/await** patterns throughout all handlers
- **Lazy loading** prevention through explicit includes
- **Caching** strategies for frequently accessed data
- **Pagination** support for large datasets
- **Query optimization** through proper repository patterns

## 🔒 Security

- **Input validation** through FluentValidation
- **Authorization** policies (when implemented)
- **Data sanitization** in DTOs
- **Audit logging** for sensitive operations

## 📊 Monitoring and Logging

- **Structured logging** in all handlers
- **Performance metrics** collection
- **Error tracking** and reporting
- **Health checks** for dependencies

## 🔄 Extension Points

The application layer is designed for extensibility:

- **New commands/queries** can be easily added
- **Pipeline behaviors** for cross-cutting concerns
- **Custom validators** for complex business rules
- **Event sourcing** support (future enhancement)
- **Caching behaviors** for performance optimization

## 📝 Best Practices

1. **Single Responsibility** - Each handler has one responsibility
2. **Dependency Inversion** - Depend on abstractions, not concretions
3. **Immutable DTOs** - Use records for data transfer objects
4. **Explicit Validation** - Validate all inputs explicitly
5. **Error Handling** - Consistent error handling patterns
6. **Testing** - Comprehensive unit test coverage
7. **Documentation** - Clear XML documentation for public APIs