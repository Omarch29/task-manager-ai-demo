# Design Document

## Overview

The Real-Time Task Management System is a full-stack web application built with Clean Architecture principles, implementing CQRS pattern with MediatR. The system provides real-time synchronization of task data across multiple clients using SignalR, and includes AI-powered summarization capabilities.

## Architecture

### Clean Architecture with CQRS

```mermaid
graph TB
    subgraph "Frontend Layer"
        RC[React + Vite]
        SRC[SignalR Client]
        UI[ShadCN Components]
    end
    
    subgraph "API Layer"
        API[.NET Core Minimal API]
        SRH[SignalR Hub]
    end
    
    subgraph "Application Layer"
        MED[MediatR]
        CMD[Commands]
        QRY[Queries]
        DTO[DTOs]
        MAP[AutoMapper Profiles]
        VAL[Validators]
    end
    
    subgraph "Domain Layer"
        ENT[Domain Entities]
        INT[Domain Interfaces]
        SRV[Domain Services]
    end
    
    subgraph "Infrastructure Layer"
        EF[Entity Framework Core]
        REPO[Repositories]
        DB[(SQL Database)]
        AI[AI Service Implementation]
    end
    
    RC --> API
    RC --> SRC
    SRC --> SRH
    API --> MED
    SRH --> MED
    MED --> CMD
    MED --> QRY
    CMD --> ENT
    QRY --> ENT
    MAP --> DTO
    EF --> REPO
    REPO --> DB
    AI --> DB
```

### Technology Stack

**Backend:**
- .NET 7 Minimal APIs
- MediatR for CQRS implementation
- Entity Framework Core 7
- AutoMapper for object mapping
- FluentValidation for input validation
- SignalR for real-time communication
- SQL Server/SQLite for data persistence

**Frontend:**
- React 18 with Vite
- ShadCN UI component library
- Microsoft SignalR JavaScript client
- Axios for HTTP requests
- Tailwind CSS (included with ShadCN)

### Project Structure

**Backend Solution Structure:**
```
TaskManager.API/          # Minimal API layer
TaskManager.Application/  # CQRS, DTOs, Mapping
TaskManager.Domain/       # Entities, Interfaces
TaskManager.Infrastructure/ # EF Core, Repositories
```

## Components and Interfaces

### Domain Layer

#### Task Entity
```csharp
namespace TaskManager.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        
        public static TaskItem Create(string title, string description)
        {
            return new TaskItem
            {
                Title = title,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
```

#### Domain Interfaces
```csharp
namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
    }
    
    public interface IAiSummarizationService
    {
        Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks);
    }
}
```

### Application Layer

#### CQRS Commands and Queries
```csharp
// Commands/CreateTaskCommand.cs
namespace TaskManager.Application.Tasks.Commands
{
    public record CreateTaskCommand(string Title, string Description) : IRequest<TaskDto>;
    
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
    {
        // Implementation with repository and mapper
    }
}

// Queries/GetAllTasksQuery.cs
namespace TaskManager.Application.Tasks.Queries
{
    public record GetAllTasksQuery : IRequest<IEnumerable<TaskDto>>;
    
    public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskDto>>
    {
        // Implementation with repository and mapper
    }
}

// Commands/SummarizeTasksCommand.cs
namespace TaskManager.Application.Tasks.Commands
{
    public record SummarizeTasksCommand : IRequest<string>;
    
    public class SummarizeTasksCommandHandler : IRequestHandler<SummarizeTasksCommand, string>
    {
        // Implementation with AI service
    }
}
```

#### DTOs
```csharp
namespace TaskManager.Application.Tasks.DTOs
{
    public record TaskDto(int Id, string Title, string Description, DateTime CreatedAt);
    public record CreateTaskDto(string Title, string Description);
}
```

#### AutoMapper Profiles
```csharp
namespace TaskManager.Application.Mappings
{
    public class TaskMappingProfile : Profile
    {
        public TaskMappingProfile()
        {
            CreateMap<TaskItem, TaskDto>();
            CreateMap<CreateTaskDto, TaskItem>();
        }
    }
}
```

### Infrastructure Layer

#### Database Context
```csharp
namespace TaskManager.Infrastructure.Data
{
    public class TaskDbContext : DbContext
    {
        public DbSet<TaskItem> Tasks { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            });
        }
    }
}
```

#### Repository Implementation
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
        
        // Implementation of repository methods
    }
}
```

### API Layer

#### SignalR Hub
```csharp
namespace TaskManager.API.Hubs
{
    public class TaskHub : Hub
    {
        public async Task JoinTaskGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "TaskUpdates");
        }
    }
}
```

#### Minimal API Endpoints
```csharp
// Program.cs endpoint mappings
app.MapGet("/api/tasks", async (IMediator mediator) =>
{
    var tasks = await mediator.Send(new GetAllTasksQuery());
    return Results.Ok(tasks);
});

app.MapPost("/api/tasks", async (CreateTaskDto dto, IMediator mediator, IHubContext<TaskHub> hubContext) =>
{
    var command = new CreateTaskCommand(dto.Title, dto.Description);
    var task = await mediator.Send(command);
    
    await hubContext.Clients.Group("TaskUpdates").SendAsync("TaskAdded", task);
    
    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapPost("/api/tasks/summarize", async (IMediator mediator) =>
{
    var summary = await mediator.Send(new SummarizeTasksCommand());
    return Results.Ok(new { Summary = summary });
});
```

## Data Models

### Frontend TypeScript Interfaces
```typescript
interface Task {
  id: number;
  title: string;
  description: string;
  createdAt: string;
}

interface CreateTaskRequest {
  title: string;
  description: string;
}

interface SummaryResponse {
  summary: string;
}
```

## Frontend Components (ShadCN + React)

### Component Structure
```
src/
├── components/
│   ├── ui/              # ShadCN components
│   ├── TaskList.tsx
│   ├── TaskForm.tsx
│   ├── TaskSummary.tsx
│   └── TaskCard.tsx
├── hooks/
│   ├── useSignalR.ts
│   └── useTasks.ts
├── services/
│   ├── api.ts
│   └── signalr.ts
└── types/
    └── task.ts
```

### Key Components
```typescript
// TaskForm.tsx - Using ShadCN Form components
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Textarea } from "@/components/ui/textarea"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"

// TaskList.tsx - Using ShadCN Card components
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"

// TaskSummary.tsx - Using ShadCN Alert components
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
```

## Error Handling

### Backend Error Handling
- Global exception middleware for unhandled exceptions
- FluentValidation for command/query validation
- MediatR pipeline behaviors for cross-cutting concerns
- Repository-level error handling with proper logging

### Frontend Error Handling
- React Error Boundaries for component-level errors
- Axios interceptors for API error handling
- SignalR connection retry logic with exponential backoff
- Toast notifications using ShadCN Toast component

## Testing Strategy

### Backend Testing
- Unit tests for command/query handlers
- Integration tests for API endpoints with WebApplicationFactory
- Repository tests with in-memory database
- SignalR hub tests with test clients

### Frontend Testing
- Component tests with React Testing Library
- Hook tests for custom hooks (useSignalR, useTasks)
- Integration tests for SignalR connectivity
- E2E tests with Playwright

## Performance Considerations

### Backend Performance
- MediatR pipeline caching for frequently accessed data
- EF Core query optimization with proper includes
- SignalR connection scaling with Redis backplane
- Async/await patterns throughout all layers

### Frontend Performance
- React.memo for expensive components
- useMemo and useCallback for optimization
- Vite's built-in code splitting
- ShadCN's optimized component bundle

## Security Considerations

### API Security
- Input validation through FluentValidation
- CORS configuration for frontend access
- Rate limiting middleware
- SQL injection prevention through EF Core parameterized queries

### SignalR Security
- Connection authentication if required
- Message validation in hub methods
- Group-based message broadcasting