using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Infrastructure.Data;
using Xunit;

namespace TaskManager.API.Tests;

public class TaskHubIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IAsyncDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _httpClient;
    private HubConnection? _hubConnection;

    public TaskHubIntegrationTests(WebApplicationFactory<Program> factory)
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
                    options.UseInMemoryDatabase("TestDb_SignalR_" + Guid.NewGuid());
                });
            })
            .ConfigureAppConfiguration((context, config) =>
            {
                // Add test configuration to disable AI service validation
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AiService:ApiKey"] = "test-api-key",
                    ["AiService:BaseUrl"] = "https://test.openai.com",
                    ["AiService:Model"] = "gpt-3.5-turbo"
                });
            });
        });

        _httpClient = _factory.CreateClient();
    }

    private async Task<HubConnection> CreateHubConnectionAsync()
    {
        var hubConnection = new HubConnectionBuilder()
            .WithUrl("http://localhost/taskHub", options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .Build();

        await hubConnection.StartAsync();
        return hubConnection;
    }

    [Fact]
    public async Task TaskHub_CanConnect_Successfully()
    {
        // Act
        _hubConnection = await CreateHubConnectionAsync();

        // Assert
        Assert.Equal(HubConnectionState.Connected, _hubConnection.State);
    }

    [Fact]
    public async Task TaskHub_JoinTaskGroup_DoesNotThrowException()
    {
        // Arrange
        _hubConnection = await CreateHubConnectionAsync();

        // Act & Assert - Should not throw
        await _hubConnection.InvokeAsync("JoinTaskGroup");
    }

    [Fact]
    public async Task TaskHub_JoinCompletedTasksGroup_DoesNotThrowException()
    {
        // Arrange
        _hubConnection = await CreateHubConnectionAsync();

        // Act & Assert - Should not throw
        await _hubConnection.InvokeAsync("JoinCompletedTasksGroup");
    }

    [Fact]
    public async Task TaskHub_ReceivesTaskAddedEvent_WhenTaskIsCreated()
    {
        // Arrange
        _hubConnection = await CreateHubConnectionAsync();
        await _hubConnection.InvokeAsync("JoinTaskGroup");

        TaskDto? receivedTask = null;
        var taskReceivedEvent = new TaskCompletionSource<bool>();

        _hubConnection.On<TaskDto>("TaskAdded", (task) =>
        {
            receivedTask = task;
            taskReceivedEvent.SetResult(true);
        });

        // Act - Create a task via HTTP API
        var createTaskDto = new CreateTaskDto("SignalR Test Task", "SignalR Test Description");
        var response = await _httpClient.PostAsJsonAsync("/api/tasks", createTaskDto);
        response.EnsureSuccessStatusCode();

        // Wait for SignalR event (with timeout)
        var eventReceived = await taskReceivedEvent.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.True(eventReceived);
        Assert.NotNull(receivedTask);
        Assert.Equal("SignalR Test Task", receivedTask.Title);
        Assert.Equal("SignalR Test Description", receivedTask.Description);
    }

    [Fact]
    public async Task TaskHub_MultipleClients_AllReceiveTaskAddedEvent()
    {
        // Arrange
        var connection1 = await CreateHubConnectionAsync();
        var connection2 = await CreateHubConnectionAsync();
        
        await connection1.InvokeAsync("JoinTaskGroup");
        await connection2.InvokeAsync("JoinTaskGroup");

        var receivedTasks = new List<TaskDto>();
        var tasksReceivedEvent = new TaskCompletionSource<bool>();
        var receivedCount = 0;

        void OnTaskAdded(TaskDto task)
        {
            receivedTasks.Add(task);
            Interlocked.Increment(ref receivedCount);
            if (receivedCount >= 2) // Both clients received the event
            {
                tasksReceivedEvent.SetResult(true);
            }
        }

        connection1.On<TaskDto>("TaskAdded", OnTaskAdded);
        connection2.On<TaskDto>("TaskAdded", OnTaskAdded);

        // Act - Create a task via HTTP API
        var createTaskDto = new CreateTaskDto("Multi-Client Test", "Multi-Client Description");
        var response = await _httpClient.PostAsJsonAsync("/api/tasks", createTaskDto);
        response.EnsureSuccessStatusCode();

        // Wait for SignalR events (with timeout)
        var eventsReceived = await tasksReceivedEvent.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.True(eventsReceived);
        Assert.Equal(2, receivedTasks.Count);
        Assert.All(receivedTasks, task =>
        {
            Assert.Equal("Multi-Client Test", task.Title);
            Assert.Equal("Multi-Client Description", task.Description);
        });

        // Cleanup
        await connection1.DisposeAsync();
        await connection2.DisposeAsync();
    }

    [Fact]
    public async Task TaskHub_ReceivesTaskCompletedEvent_WhenTaskIsCompleted()
    {
        // Arrange
        _hubConnection = await CreateHubConnectionAsync();
        await _hubConnection.InvokeAsync("JoinTaskGroup");
        await _hubConnection.InvokeAsync("JoinCompletedTasksGroup");

        // First create a task
        var createTaskDto = new CreateTaskDto("Task to Complete", "Task Description");
        var createResponse = await _httpClient.PostAsJsonAsync("/api/tasks", createTaskDto);
        createResponse.EnsureSuccessStatusCode();
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>();

        TaskDto? receivedCompletedTask = null;
        var taskCompletedEvent = new TaskCompletionSource<bool>();

        _hubConnection.On<TaskDto>("TaskCompleted", (task) =>
        {
            receivedCompletedTask = task;
            taskCompletedEvent.SetResult(true);
        });

        // Act - Complete the task via HTTP API
        var completeResponse = await _httpClient.PutAsync($"/api/tasks/{createdTask!.Id}/complete", null);
        completeResponse.EnsureSuccessStatusCode();

        // Wait for SignalR event (with timeout)
        var eventReceived = await taskCompletedEvent.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.True(eventReceived);
        Assert.NotNull(receivedCompletedTask);
        Assert.Equal(createdTask.Id, receivedCompletedTask.Id);
        Assert.True(receivedCompletedTask.IsCompleted);
        Assert.NotNull(receivedCompletedTask.CompletedAt);
    }

    [Fact]
    public async Task TaskHub_MultipleClients_AllReceiveTaskCompletedEvent()
    {
        // Arrange
        var connection1 = await CreateHubConnectionAsync();
        var connection2 = await CreateHubConnectionAsync();
        
        await connection1.InvokeAsync("JoinCompletedTasksGroup");
        await connection2.InvokeAsync("JoinCompletedTasksGroup");

        // First create a task
        var createTaskDto = new CreateTaskDto("Multi-Client Complete Test", "Multi-Client Description");
        var createResponse = await _httpClient.PostAsJsonAsync("/api/tasks", createTaskDto);
        createResponse.EnsureSuccessStatusCode();
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>();

        var receivedTasks = new List<TaskDto>();
        var tasksCompletedEvent = new TaskCompletionSource<bool>();
        var receivedCount = 0;

        void OnTaskCompleted(TaskDto task)
        {
            receivedTasks.Add(task);
            Interlocked.Increment(ref receivedCount);
            if (receivedCount >= 2) // Both clients received the event
            {
                tasksCompletedEvent.SetResult(true);
            }
        }

        connection1.On<TaskDto>("TaskCompleted", OnTaskCompleted);
        connection2.On<TaskDto>("TaskCompleted", OnTaskCompleted);

        // Act - Complete the task via HTTP API
        var completeResponse = await _httpClient.PutAsync($"/api/tasks/{createdTask!.Id}/complete", null);
        completeResponse.EnsureSuccessStatusCode();

        // Wait for SignalR events (with timeout)
        var eventsReceived = await tasksCompletedEvent.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.True(eventsReceived);
        Assert.Equal(2, receivedTasks.Count);
        Assert.All(receivedTasks, task =>
        {
            Assert.Equal(createdTask.Id, task.Id);
            Assert.True(task.IsCompleted);
            Assert.NotNull(task.CompletedAt);
        });

        // Cleanup
        await connection1.DisposeAsync();
        await connection2.DisposeAsync();
    }

    [Fact]
    public async Task TaskHub_ConnectionResilience_ReconnectsAfterDisconnection()
    {
        // Arrange
        _hubConnection = await CreateHubConnectionAsync();
        await _hubConnection.InvokeAsync("JoinTaskGroup");

        // Act - Simulate disconnection and reconnection
        await _hubConnection.StopAsync();
        Assert.Equal(HubConnectionState.Disconnected, _hubConnection.State);

        await _hubConnection.StartAsync();

        // Assert
        Assert.Equal(HubConnectionState.Connected, _hubConnection.State);
        
        // Verify we can still join the group after reconnection
        await _hubConnection.InvokeAsync("JoinTaskGroup");
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.DisposeAsync();
        }
        _httpClient.Dispose();
    }
}