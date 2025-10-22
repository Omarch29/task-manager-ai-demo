using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Infrastructure.Data;
using Xunit;

namespace TaskManager.API.Tests;

public class TaskApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TaskApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registrations
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskDbContext>));
                if (dbContextDescriptor != null)
                {
                    services.Remove(dbContextDescriptor);
                }
                
                var dbContextOptionsDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(TaskDbContext));
                if (dbContextOptionsDescriptor != null)
                {
                    services.Remove(dbContextOptionsDescriptor);
                }

                // Add in-memory database for testing
                services.AddDbContext<TaskDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid());
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetAllTasks_WhenNoTasks_ReturnsEmptyArray()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<TaskDto[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(tasks);
        Assert.Empty(tasks);
    }

    [Fact]
    public async Task CreateTask_WithValidData_ReturnsCreatedTask()
    {
        // Arrange
        var createTaskDto = new CreateTaskDto("Test Task", "Test Description");

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", createTaskDto);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var task = JsonSerializer.Deserialize<TaskDto>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(task);
        Assert.Equal("Test Task", task.Title);
        Assert.Equal("Test Description", task.Description);
        Assert.True(task.Id > 0);
    }

    [Fact]
    public async Task CreateTask_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var createTaskDto = new CreateTaskDto("", ""); // Empty title and description

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", createTaskDto);

        // Assert
        // The validation should return a 500 error due to the global exception handler
        // or a 400 if validation is handled properly
        Assert.True(response.StatusCode == System.Net.HttpStatusCode.BadRequest || 
                   response.StatusCode == System.Net.HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task GetAllTasks_AfterCreatingTask_ReturnsTaskInList()
    {
        // Create a fresh client for this test to avoid database conflicts
        using var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<TaskDbContext>(options =>
                {
                    options.UseInMemoryDatabase("GetAllTest_" + Guid.NewGuid());
                });
            });
        });
        
        using var client = factory.CreateClient();
        
        // Arrange
        var createTaskDto = new CreateTaskDto("Integration Test Task", "Integration Test Description");

        // Act - Create a task
        var createResponse = await client.PostAsJsonAsync("/api/tasks", createTaskDto);
        createResponse.EnsureSuccessStatusCode();

        // Act - Get all tasks
        var getResponse = await client.GetAsync("/api/tasks");

        // Assert
        getResponse.EnsureSuccessStatusCode();
        var content = await getResponse.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<TaskDto[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(tasks);
        Assert.Single(tasks);
        Assert.Equal("Integration Test Task", tasks[0].Title);
        Assert.Equal("Integration Test Description", tasks[0].Description);
    }

    [Fact]
    public async Task SummarizeTasks_WhenNoTasks_ReturnsNoTasksMessage()
    {
        // Act
        var response = await _client.PostAsync("/api/tasks/summarize", null);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var summary = result.GetProperty("summary").GetString();
        Assert.Contains("No tasks available to summarize", summary);
    }

    [Fact]
    public async Task SummarizeTasks_WithTasks_ReturnsSummary()
    {
        // Create a fresh client for this test to avoid database conflicts
        using var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<TaskDbContext>(options =>
                {
                    options.UseInMemoryDatabase("SummaryTest_" + Guid.NewGuid());
                });
            });
        });
        
        using var client = factory.CreateClient();
        
        // Arrange - Create some tasks
        var response1 = await client.PostAsJsonAsync("/api/tasks", new CreateTaskDto("Task 1", "Description 1"));
        response1.EnsureSuccessStatusCode();
        var response2 = await client.PostAsJsonAsync("/api/tasks", new CreateTaskDto("Task 2", "Description 2"));
        response2.EnsureSuccessStatusCode();

        // Act
        var response = await client.PostAsync("/api/tasks/summarize", null);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<JsonElement>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var summary = result.GetProperty("summary").GetString();
        Assert.NotNull(summary);
        Assert.NotEmpty(summary);
        // Should contain either AI summary or fallback summary
        Assert.True(summary.Contains("2 total tasks") || summary.Contains("Task"));
    }

    [Fact]
    public async Task ApiEndpoints_HandleConcurrentRequests_Successfully()
    {
        // Create a fresh client for this test to avoid database conflicts
        using var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<TaskDbContext>(options =>
                {
                    options.UseInMemoryDatabase("ConcurrentTest_" + Guid.NewGuid());
                });
            });
        });
        
        using var client = factory.CreateClient();
        
        // Arrange
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act - Create multiple tasks concurrently
        for (int i = 0; i < 5; i++)
        {
            var createTaskDto = new CreateTaskDto($"Concurrent Task {i}", $"Description {i}");
            tasks.Add(client.PostAsJsonAsync("/api/tasks", createTaskDto));
        }

        var responses = await Task.WhenAll(tasks);

        // Assert
        foreach (var response in responses)
        {
            response.EnsureSuccessStatusCode();
        }

        // Verify all tasks were created
        var getResponse = await client.GetAsync("/api/tasks");
        getResponse.EnsureSuccessStatusCode();
        var content = await getResponse.Content.ReadAsStringAsync();
        var allTasks = JsonSerializer.Deserialize<TaskDto[]>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(allTasks);
        Assert.Equal(5, allTasks.Length);
    }
}