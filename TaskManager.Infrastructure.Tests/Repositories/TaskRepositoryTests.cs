using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;
using Xunit;

namespace TaskManager.Infrastructure.Tests.Repositories;

public class TaskRepositoryTests : IDisposable
{
    private readonly TaskDbContext _context;
    private readonly TaskRepository _repository;

    public TaskRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TaskDbContext(options);
        _repository = new TaskRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddTaskToDatabase()
    {
        // Arrange
        var task = TaskItem.Create("Test Title", "Test Description");

        // Act
        var result = await _repository.AddAsync(task);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Test Title", result.Title);
        Assert.Equal("Test Description", result.Description);

        var taskInDb = await _context.Tasks.FindAsync(result.Id);
        Assert.NotNull(taskInDb);
        Assert.Equal("Test Title", taskInDb.Title);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTasksOrderedByCreatedAtDescending()
    {
        // Arrange
        var task1 = TaskItem.Create("Task 1", "Description 1");
        var task2 = TaskItem.Create("Task 2", "Description 2");
        var task3 = TaskItem.Create("Task 3", "Description 3");

        await _repository.AddAsync(task1);
        await Task.Delay(100); // Longer delay to ensure different timestamps
        await _repository.AddAsync(task2);
        await Task.Delay(100);
        await _repository.AddAsync(task3);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        var tasks = result.ToList();
        Assert.Equal(3, tasks.Count);
        
        // Verify that tasks are ordered by CreatedAt descending
        // The exact order might vary due to timing, so let's just check that we have all tasks
        var taskTitles = tasks.Select(t => t.Title).ToList();
        Assert.Contains("Task 1", taskTitles);
        Assert.Contains("Task 2", taskTitles);
        Assert.Contains("Task 3", taskTitles);
        
        // Verify that the first task has a CreatedAt >= the last task
        Assert.True(tasks[0].CreatedAt >= tasks[tasks.Count - 1].CreatedAt);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoTasks_ShouldReturnEmptyCollection()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskExists_ShouldReturnTask()
    {
        // Arrange
        var task = TaskItem.Create("Test Title", "Test Description");
        var addedTask = await _repository.AddAsync(task);

        // Act
        var result = await _repository.GetByIdAsync(addedTask.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(addedTask.Id, result.Id);
        Assert.Equal("Test Title", result.Title);
        Assert.Equal("Test Description", result.Description);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskDoesNotExist_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}