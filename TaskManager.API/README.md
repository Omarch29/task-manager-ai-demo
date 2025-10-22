# TaskManager.API

The Web API layer of the Real-Time Task Management System, built with .NET 7 Minimal APIs and SignalR for real-time communication.

## 🏗️ Architecture

This layer serves as the entry point for the application, handling HTTP requests and real-time SignalR connections. It follows the Minimal API pattern for lightweight, high-performance endpoints.

## 📋 API Endpoints

### Task Management

#### GET /api/tasks
Retrieves all tasks from the system.

**Response:**
```json
[
  {
    "id": 1,
    "title": "Sample Task",
    "description": "Task description",
    "createdAt": "2023-10-21T10:30:00Z"
  }
]
```

#### POST /api/tasks
Creates a new task.

**Request Body:**
```json
{
  "title": "New Task",
  "description": "Task description"
}
```

**Response:**
```json
{
  "id": 2,
  "title": "New Task",
  "description": "Task description",
  "createdAt": "2023-10-21T10:35:00Z"
}
```

**Status Codes:**
- `201 Created` - Task created successfully
- `400 Bad Request` - Invalid input data
- `500 Internal Server Error` - Server error

#### POST /api/tasks/summarize
Generates an AI-powered summary of all tasks using OpenAI's GPT models.

**Response:**
```json
{
  "summary": "Current tasks focus on development activities including API implementation and frontend components. Recent activity shows 3 new tasks created this week, with priorities on backend API development and frontend component integration."
}
```

**Status Codes:**
- `200 OK` - Summary generated successfully
- `400 Bad Request` - No tasks available to summarize
- `500 Internal Server Error` - AI service error or configuration issue

**Note:** Requires valid OpenAI API key configuration.

## 🔄 SignalR Hub

### TaskHub

The SignalR hub manages real-time communication between the server and connected clients.

#### Connection
```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/taskHub")
    .build();
```

#### Events

**TaskAdded**
Broadcasted when a new task is created.
```javascript
connection.on("TaskAdded", (task) => {
    console.log("New task added:", task);
});
```

#### Methods

**JoinTaskGroup**
Joins the client to the task updates group.
```javascript
await connection.invoke("JoinTaskGroup");
```

## 🛠️ Configuration

### Program.cs Structure

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSignalR();

var app = builder.Build();

// Configure pipeline
app.UseGlobalExceptionMiddleware();
app.UseCors();
app.MapHub<TaskHub>("/taskHub");

// Map endpoints
app.MapTaskEndpoints();

app.Run();
```

### CORS Configuration

CORS is configured to allow requests from the frontend application:

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173", "https://yourdomain.com"]
  }
}
```

### Database Configuration

The API uses Entity Framework Core with SQLite for development:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=taskmanager.db"
  }
}
```

### AI Service Configuration

The API integrates with OpenAI for task summarization. Configuration is required in `appsettings.json`:

```json
{
  "AiService": {
    "Provider": "OpenAI",
    "BaseUrl": "https://api.openai.com/v1",
    "Model": "gpt-3.5-turbo",
    "MaxTokens": 150,
    "Temperature": 0.7,
    "TimeoutSeconds": 30,
    "MaxRetries": 3,
    "EnableFallback": true
  }
}
```

**Required:** Set your OpenAI API key using user secrets (development) or environment variables (production):

```bash
# Development (recommended)
dotnet user-secrets set "AiService:ApiKey" "your-openai-api-key"

# Production environment variable
export AiService__ApiKey="your-openai-api-key"
```

## 🧪 Testing

### Integration Tests

The API includes comprehensive integration tests using `WebApplicationFactory`:

```bash
dotnet test TaskManager.API.Tests
```

**Test Coverage:**
- Task CRUD operations
- SignalR hub functionality
- Error handling scenarios
- CORS configuration

### Manual Testing

#### Using Scalar API Documentation (Recommended)
Navigate to `/docs` when running in development mode to access the modern, interactive API documentation powered by Scalar.

#### Using Swagger UI
Navigate to `/swagger` when running in development mode to access the traditional OpenAPI documentation.

#### Using HTTP files
Use the `TaskManager.API.http` file with REST Client extensions:

```http
### Get all tasks
GET https://localhost:7001/api/tasks

### Create a new task
POST https://localhost:7001/api/tasks
Content-Type: application/json

{
  "title": "Test Task",
  "description": "This is a test task"
}

### Generate task summary
POST https://localhost:7001/api/tasks/summarize

### Test AI service health
GET https://localhost:7001/api/health/ai

### Check overall system health
GET https://localhost:7001/api/health
```

## 🎨 API Documentation

The API provides multiple ways to explore and test endpoints:

### Scalar Documentation (Recommended)
- **URL**: `/docs` or `/` (redirects to docs)
- **Features**: Modern, interactive UI with built-in testing capabilities
- **Best for**: Testing endpoints, exploring API structure, and understanding request/response formats

### Swagger UI (Traditional)
- **URL**: `/swagger`
- **Features**: Standard OpenAPI documentation interface
- **Best for**: Viewing raw OpenAPI specification and traditional API exploration

### Health Monitoring
- **System Health**: `/api/health` - Overall system status including database and AI service
- **AI Health**: `/api/health/ai` - Specific AI service health and configuration status

## 🔧 Middleware

### Global Exception Middleware

Handles unhandled exceptions and returns consistent error responses:

```csharp
public class GlobalExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
}
```

## 🚀 Deployment

### Development
```bash
# Ensure OpenAI API key is configured first
dotnet user-secrets set "AiService:ApiKey" "your-openai-api-key"

# Run the application
dotnet run --project TaskManager.API
```

### Production
```bash
dotnet publish -c Release -o ./publish
```

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
COPY ./publish .
EXPOSE 80
ENV AiService__ApiKey=""
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]
```

**Production Environment Variables:**
- `AiService__ApiKey` - Your OpenAI API key (required)
- `ConnectionStrings__DefaultConnection` - Database connection string

## 📊 Performance Considerations

- **Minimal APIs** for reduced overhead
- **Async/await** patterns throughout
- **SignalR scaling** with Redis backplane for multiple instances
- **EF Core** query optimization
- **Response caching** for read-heavy operations

## 🔒 Security

- **Input validation** through FluentValidation
- **CORS** properly configured
- **HTTPS** enforced in production
- **Rate limiting** middleware (configurable)
- **SQL injection** prevention through EF Core

## 📝 Logging

Structured logging is configured using the built-in .NET logging framework:

```csharp
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
});
```

Log levels can be configured in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```