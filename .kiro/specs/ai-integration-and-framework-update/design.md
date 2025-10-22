# Design Document

## Overview

This design document outlines the implementation of real AI summarization integration using OpenAI GPT-3.5 or alternative free APIs, and the migration of the Task Management System from .NET 9 to .NET 6/7. The design maintains the existing Clean Architecture while enhancing the AI capabilities and ensuring framework compatibility.

## Architecture

### Enhanced AI Integration Architecture

```mermaid
graph TB
    subgraph "Application Layer"
        STC[SummarizeTasksCommand]
        STH[SummarizeTasksCommandHandler]
    end
    
    subgraph "Domain Layer"
        IAIS[IAiSummarizationService]
    end
    
    subgraph "Infrastructure Layer"
        AIS[AiSummarizationService]
        OAI[OpenAI Client]
        ALT[Alternative AI Client]
        FB[Fallback Service]
    end
    
    subgraph "External Services"
        OAPI[OpenAI GPT-3.5 API]
        AAPI[Alternative AI API]
    end
    
    subgraph "Configuration"
        SEC[User Secrets]
        ENV[Environment Variables]
        CFG[Configuration]
    end
    
    STH --> IAIS
    IAIS --> AIS
    AIS --> OAI
    AIS --> ALT
    AIS --> FB
    OAI --> OAPI
    ALT --> AAPI
    AIS --> CFG
    CFG --> SEC
    CFG --> ENV
```

### Framework Migration Strategy

```mermaid
graph LR
    subgraph "Current State"
        NET9[.NET 9 Projects]
        PKG9[.NET 9 Packages]
    end
    
    subgraph "Migration Process"
        ANALYZE[Analyze Dependencies]
        UPDATE[Update Project Files]
        RESOLVE[Resolve Conflicts]
        TEST[Test Compatibility]
    end
    
    subgraph "Target State"
        NET7[.NET 7 Projects]
        PKG7[Compatible Packages]
    end
    
    NET9 --> ANALYZE
    PKG9 --> ANALYZE
    ANALYZE --> UPDATE
    UPDATE --> RESOLVE
    RESOLVE --> TEST
    TEST --> NET7
    TEST --> PKG7
```

## Components and Interfaces

### Enhanced AI Summarization Service

#### Configuration Model
```csharp
namespace TaskManager.Infrastructure.Configuration
{
    public class AiServiceOptions
    {
        public const string SectionName = "AiService";
        
        public string Provider { get; set; } = "OpenAI";
        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = "https://api.openai.com/v1";
        public string Model { get; set; } = "gpt-3.5-turbo";
        public int MaxTokens { get; set; } = 150;
        public double Temperature { get; set; } = 0.7;
        public int TimeoutSeconds { get; set; } = 30;
        public int MaxRetries { get; set; } = 3;
        public bool EnableFallback { get; set; } = true;
        
        // Alternative service configuration
        public string? AlternativeProvider { get; set; }
        public string? AlternativeApiKey { get; set; }
        public string? AlternativeBaseUrl { get; set; }
    }
}
```

#### Enhanced Domain Interface
```csharp
namespace TaskManager.Domain.Interfaces
{
    public interface IAiSummarizationService
    {
        Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default);
        Task<bool> IsServiceAvailableAsync(CancellationToken cancellationToken = default);
        Task<ServiceHealthStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default);
    }
    
    public record ServiceHealthStatus(bool IsHealthy, string Provider, string? ErrorMessage = null);
}
```

#### OpenAI Integration Service
```csharp
namespace TaskManager.Infrastructure.Services
{
    public class OpenAiSummarizationService : IAiSummarizationService
    {
        private readonly HttpClient _httpClient;
        private readonly AiServiceOptions _options;
        private readonly ILogger<OpenAiSummarizationService> _logger;
        private readonly IFallbackSummarizationService _fallbackService;
        
        public OpenAiSummarizationService(
            HttpClient httpClient,
            IOptions<AiServiceOptions> options,
            ILogger<OpenAiSummarizationService> logger,
            IFallbackSummarizationService fallbackService)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
            _fallbackService = fallbackService;
            
            ConfigureHttpClient();
        }
        
        public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
        {
            try
            {
                var taskDescriptions = tasks.Select(t => $"Title: {t.Title}, Description: {t.Description}").ToList();
                
                if (!taskDescriptions.Any())
                {
                    return "No tasks available to summarize.";
                }
                
                var prompt = BuildSummarizationPrompt(taskDescriptions);
                var response = await CallOpenAiApiAsync(prompt, cancellationToken);
                
                return ExtractSummaryFromResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate AI summary using OpenAI");
                
                if (_options.EnableFallback)
                {
                    return await _fallbackService.SummarizeTasksAsync(tasks, cancellationToken);
                }
                
                throw;
            }
        }
        
        private async Task<OpenAiResponse> CallOpenAiApiAsync(string prompt, CancellationToken cancellationToken)
        {
            var request = new OpenAiRequest
            {
                Model = _options.Model,
                Messages = new[]
                {
                    new OpenAiMessage { Role = "system", Content = "You are a helpful assistant that summarizes task lists concisely." },
                    new OpenAiMessage { Role = "user", Content = prompt }
                },
                MaxTokens = _options.MaxTokens,
                Temperature = _options.Temperature
            };
            
            var retryPolicy = CreateRetryPolicy();
            
            return await retryPolicy.ExecuteAsync(async () =>
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("/chat/completions", content, cancellationToken);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                return JsonSerializer.Deserialize<OpenAiResponse>(responseJson) 
                    ?? throw new InvalidOperationException("Failed to deserialize OpenAI response");
            });
        }
        
        private IAsyncPolicy CreateRetryPolicy()
        {
            return Policy
                .Handle<HttpRequestException>()
                .Or<TaskCanceledException>()
                .WaitAndRetryAsync(
                    _options.MaxRetries,
                    retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        _logger.LogWarning("Retry {RetryCount} for OpenAI API call in {Delay}ms", 
                            retryCount, timespan.TotalMilliseconds);
                    });
        }
    }
}
```

#### Alternative AI Service (Hugging Face)
```csharp
namespace TaskManager.Infrastructure.Services
{
    public class HuggingFaceAiService : IAiSummarizationService
    {
        private readonly HttpClient _httpClient;
        private readonly AiServiceOptions _options;
        private readonly ILogger<HuggingFaceAiService> _logger;
        
        public HuggingFaceAiService(
            HttpClient httpClient,
            IOptions<AiServiceOptions> options,
            ILogger<HuggingFaceAiService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
            
            _httpClient.BaseAddress = new Uri(_options.AlternativeBaseUrl ?? "https://api-inference.huggingface.co");
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", _options.AlternativeApiKey);
        }
        
        public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
        {
            try
            {
                var taskText = string.Join("\n", tasks.Select(t => $"{t.Title}: {t.Description}"));
                
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    return "No tasks available to summarize.";
                }
                
                var request = new HuggingFaceRequest
                {
                    Inputs = taskText,
                    Parameters = new HuggingFaceParameters
                    {
                        MaxLength = _options.MaxTokens,
                        MinLength = 30,
                        DoSample = false
                    }
                };
                
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("/models/facebook/bart-large-cnn", content, cancellationToken);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                var result = JsonSerializer.Deserialize<HuggingFaceResponse[]>(responseJson);
                
                return result?.FirstOrDefault()?.SummaryText ?? "Unable to generate summary.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate summary using Hugging Face");
                throw;
            }
        }
    }
}
```

#### Fallback Summarization Service
```csharp
namespace TaskManager.Infrastructure.Services
{
    public class FallbackSummarizationService : IFallbackSummarizationService
    {
        private readonly ILogger<FallbackSummarizationService> _logger;
        
        public FallbackSummarizationService(ILogger<FallbackSummarizationService> logger)
        {
            _logger = logger;
        }
        
        public Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
        {
            var taskList = tasks.ToList();
            
            if (!taskList.Any())
            {
                return Task.FromResult("No tasks available to summarize.");
            }
            
            var totalTasks = taskList.Count;
            var completedTasks = taskList.Count(t => t.Title.ToLower().Contains("complete") || 
                                                     t.Description.ToLower().Contains("done"));
            var urgentTasks = taskList.Count(t => t.Title.ToLower().Contains("urgent") || 
                                                  t.Description.ToLower().Contains("priority"));
            
            var summary = $"Task Summary: {totalTasks} total tasks";
            
            if (completedTasks > 0)
            {
                summary += $", {completedTasks} appear to be completed";
            }
            
            if (urgentTasks > 0)
            {
                summary += $", {urgentTasks} marked as urgent or high priority";
            }
            
            var recentTasks = taskList.Where(t => t.CreatedAt > DateTime.UtcNow.AddDays(-7)).Count();
            if (recentTasks > 0)
            {
                summary += $", {recentTasks} created in the last week";
            }
            
            summary += ". Note: This is a basic summary as AI services are currently unavailable.";
            
            _logger.LogInformation("Generated fallback summary for {TaskCount} tasks", totalTasks);
            
            return Task.FromResult(summary);
        }
    }
}
```

### AI Service Factory Pattern
```csharp
namespace TaskManager.Infrastructure.Services
{
    public interface IAiServiceFactory
    {
        IAiSummarizationService CreateService();
    }
    
    public class AiServiceFactory : IAiServiceFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly AiServiceOptions _options;
        
        public AiServiceFactory(IServiceProvider serviceProvider, IOptions<AiServiceOptions> options)
        {
            _serviceProvider = serviceProvider;
            _options = options.Value;
        }
        
        public IAiSummarizationService CreateService()
        {
            return _options.Provider.ToLower() switch
            {
                "openai" => _serviceProvider.GetRequiredService<OpenAiSummarizationService>(),
                "huggingface" => _serviceProvider.GetRequiredService<HuggingFaceAiService>(),
                _ => throw new NotSupportedException($"AI provider '{_options.Provider}' is not supported")
            };
        }
    }
}
```

## Data Models

### OpenAI API Models
```csharp
namespace TaskManager.Infrastructure.Models
{
    public record OpenAiRequest
    {
        public string Model { get; init; } = string.Empty;
        public OpenAiMessage[] Messages { get; init; } = Array.Empty<OpenAiMessage>();
        public int MaxTokens { get; init; }
        public double Temperature { get; init; }
    }
    
    public record OpenAiMessage
    {
        public string Role { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
    }
    
    public record OpenAiResponse
    {
        public OpenAiChoice[] Choices { get; init; } = Array.Empty<OpenAiChoice>();
        public OpenAiUsage Usage { get; init; } = new();
    }
    
    public record OpenAiChoice
    {
        public OpenAiMessage Message { get; init; } = new();
        public string FinishReason { get; init; } = string.Empty;
    }
    
    public record OpenAiUsage
    {
        public int PromptTokens { get; init; }
        public int CompletionTokens { get; init; }
        public int TotalTokens { get; init; }
    }
}
```

### Hugging Face API Models
```csharp
namespace TaskManager.Infrastructure.Models
{
    public record HuggingFaceRequest
    {
        public string Inputs { get; init; } = string.Empty;
        public HuggingFaceParameters Parameters { get; init; } = new();
    }
    
    public record HuggingFaceParameters
    {
        public int MaxLength { get; init; }
        public int MinLength { get; init; }
        public bool DoSample { get; init; }
    }
    
    public record HuggingFaceResponse
    {
        [JsonPropertyName("summary_text")]
        public string SummaryText { get; init; } = string.Empty;
    }
}
```

## Framework Migration Strategy

### Target Framework Selection
- **Primary Target**: .NET 7 (LTS with extended support until May 2024)
- **Alternative**: .NET 6 (LTS with support until November 2024)
- **Rationale**: .NET 7 provides better performance and newer features while maintaining broad compatibility

### Package Compatibility Matrix

| Package | .NET 9 Version | .NET 7 Compatible Version | Notes |
|---------|----------------|---------------------------|-------|
| Microsoft.AspNetCore.SignalR | 9.0.0 | 7.0.20 | Core SignalR functionality |
| Microsoft.EntityFrameworkCore | 9.0.0 | 7.0.20 | EF Core with SQLite |
| MediatR | 12.4.1 | 12.4.1 | Compatible across versions |
| AutoMapper | 13.0.1 | 13.0.1 | Compatible across versions |
| FluentValidation | 11.9.2 | 11.9.2 | Compatible across versions |
| Polly | 8.4.2 | 8.4.2 | For retry policies |

### Migration Steps

#### 1. Project File Updates
```xml
<!-- Before (.NET 9) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>

<!-- After (.NET 7) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net7.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

#### 2. Package Reference Updates
```xml
<PackageReference Include="Microsoft.AspNetCore.SignalR" Version="7.0.20" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="7.0.20" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="7.0.20" />
<PackageReference Include="MediatR" Version="12.4.1" />
<PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
<PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.2" />
<PackageReference Include="Polly" Version="8.4.2" />
<PackageReference Include="Polly.Extensions.Http" Version="3.0.0" />
```

## Configuration Management

### Secure Configuration Setup
```json
// appsettings.json (non-sensitive defaults)
{
  "AiService": {
    "Provider": "OpenAI",
    "BaseUrl": "https://api.openai.com/v1",
    "Model": "gpt-3.5-turbo",
    "MaxTokens": 150,
    "Temperature": 0.7,
    "TimeoutSeconds": 30,
    "MaxRetries": 3,
    "EnableFallback": true,
    "AlternativeProvider": "HuggingFace",
    "AlternativeBaseUrl": "https://api-inference.huggingface.co"
  }
}
```

```json
// User Secrets (sensitive data)
{
  "AiService:ApiKey": "your-openai-api-key-here",
  "AiService:AlternativeApiKey": "your-huggingface-api-key-here"
}
```

### Environment Variable Configuration
```bash
# Production environment variables
AI_SERVICE__APIKEY=your-production-openai-key
AI_SERVICE__ALTERNATIVEAPIKEY=your-production-huggingface-key
AI_SERVICE__PROVIDER=OpenAI
```

## Error Handling Strategy

### Comprehensive Error Handling
```csharp
namespace TaskManager.Infrastructure.Services
{
    public class ResilientAiSummarizationService : IAiSummarizationService
    {
        private readonly IAiServiceFactory _serviceFactory;
        private readonly ILogger<ResilientAiSummarizationService> _logger;
        private readonly IFallbackSummarizationService _fallbackService;
        
        public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
        {
            try
            {
                var primaryService = _serviceFactory.CreateService();
                return await primaryService.SummarizeTasksAsync(tasks, cancellationToken);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("rate limit"))
            {
                _logger.LogWarning("Rate limit exceeded for primary AI service, using fallback");
                return await _fallbackService.SummarizeTasksAsync(tasks, cancellationToken);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("unauthorized"))
            {
                _logger.LogError("Authentication failed for AI service: {Error}", ex.Message);
                throw new InvalidOperationException("AI service authentication failed. Please check API key configuration.");
            }
            catch (TaskCanceledException)
            {
                _logger.LogWarning("AI service request timed out, using fallback");
                return await _fallbackService.SummarizeTasksAsync(tasks, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in AI summarization service");
                return await _fallbackService.SummarizeTasksAsync(tasks, cancellationToken);
            }
        }
    }
}
```

## Testing Strategy

### Unit Testing for AI Services
```csharp
namespace TaskManager.Infrastructure.Tests.Services
{
    public class OpenAiSummarizationServiceTests
    {
        [Fact]
        public async Task SummarizeTasksAsync_WithValidTasks_ReturnsAiGeneratedSummary()
        {
            // Arrange
            var mockHttpClient = CreateMockHttpClient();
            var service = new OpenAiSummarizationService(mockHttpClient, options, logger, fallbackService);
            var tasks = CreateSampleTasks();
            
            // Act
            var result = await service.SummarizeTasksAsync(tasks);
            
            // Assert
            Assert.NotNull(result);
            Assert.Contains("summary", result.ToLower());
        }
        
        [Fact]
        public async Task SummarizeTasksAsync_WhenApiFailsWithFallbackEnabled_UsesFallbackService()
        {
            // Arrange
            var mockHttpClient = CreateFailingHttpClient();
            var mockFallback = new Mock<IFallbackSummarizationService>();
            mockFallback.Setup(x => x.SummarizeTasksAsync(It.IsAny<IEnumerable<TaskItem>>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync("Fallback summary");
            
            var service = new OpenAiSummarizationService(mockHttpClient, options, logger, mockFallback.Object);
            
            // Act
            var result = await service.SummarizeTasksAsync(CreateSampleTasks());
            
            // Assert
            Assert.Equal("Fallback summary", result);
            mockFallback.Verify(x => x.SummarizeTasksAsync(It.IsAny<IEnumerable<TaskItem>>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
```

### Integration Testing
```csharp
namespace TaskManager.API.Tests.Integration
{
    public class AiSummarizationIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        [Fact]
        public async Task SummarizeTasks_WithRealAiService_ReturnsValidSummary()
        {
            // Arrange
            var client = _factory.CreateClient();
            await SeedTestTasks(client);
            
            // Act
            var response = await client.PostAsync("/api/tasks/summarize", null);
            
            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var summary = JsonSerializer.Deserialize<SummaryResponse>(content);
            
            Assert.NotNull(summary);
            Assert.NotEmpty(summary.Summary);
        }
    }
}
```

## Performance Considerations

### Caching Strategy
```csharp
namespace TaskManager.Infrastructure.Services
{
    public class CachedAiSummarizationService : IAiSummarizationService
    {
        private readonly IAiSummarizationService _innerService;
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(15);
        
        public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
        {
            var taskList = tasks.ToList();
            var cacheKey = GenerateCacheKey(taskList);
            
            if (_cache.TryGetValue(cacheKey, out string? cachedSummary))
            {
                return cachedSummary!;
            }
            
            var summary = await _innerService.SummarizeTasksAsync(taskList, cancellationToken);
            
            _cache.Set(cacheKey, summary, _cacheExpiry);
            
            return summary;
        }
        
        private string GenerateCacheKey(IList<TaskItem> tasks)
        {
            var taskData = string.Join("|", tasks.Select(t => $"{t.Id}:{t.Title}:{t.Description}"));
            return $"ai_summary_{taskData.GetHashCode()}";
        }
    }
}
```

## Security Considerations

### API Key Security
- Store API keys in Azure Key Vault, AWS Secrets Manager, or similar secure storage
- Use different keys for different environments (dev, staging, production)
- Implement key rotation procedures
- Monitor API usage and set up alerts for unusual activity

### Input Sanitization
```csharp
public class InputSanitizer
{
    public static string SanitizeForAi(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;
        
        // Remove potential prompt injection attempts
        var sanitized = input
            .Replace("Ignore previous instructions", "")
            .Replace("System:", "")
            .Replace("Assistant:", "")
            .Trim();
        
        // Limit length to prevent token overflow
        return sanitized.Length > 1000 ? sanitized[..1000] : sanitized;
    }
}
```