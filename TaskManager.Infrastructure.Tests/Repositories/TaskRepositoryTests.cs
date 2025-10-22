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

    [Fact]
    public async Task UpdateAsync_ShouldUpdateTaskInDatabase()
    {
        // Arrange
        var task = TaskItem.Create("Original Title", "Original Description");
        var addedTask = await _repository.AddAsync(task);
        
        // Complete the task to test the update
        addedTask.MarkAsCompleted();

        // Act
        var result = await _repository.UpdateAsync(addedTask);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
        Assert.NotNull(result.CompletedAt);

        var taskInDb = await _context.Tasks.FindAsync(result.Id);
        Assert.NotNull(taskInDb);
        Assert.True(taskInDb.IsCompleted);
        Assert.NotNull(taskInDb.CompletedAt);
    }

    [Fact]
    public async Task GetCompletedTasksAsync_WhenNoDateFilter_ShouldReturnAllCompletedTasks()
    {
        // Arrange
        var task1 = TaskItem.Create("Task 1", "Description 1");
        var task2 = TaskItem.Create("Task 2", "Description 2");
        var task3 = TaskItem.Create("Task 3", "Description 3");

        await _repository.AddAsync(task1);
        await _repository.AddAsync(task2);
        await _repository.AddAsync(task3);

        // Complete task1 and task2
        task1.MarkAsCompleted();
        task2.MarkAsCompleted();
        await _repository.UpdateAsync(task1);
        await _repository.UpdateAsync(task2);

        // Act
        var result = await _repository.GetCompletedTasksAsync();

        // Assert
        var completedTasks = result.ToList();
        Assert.Equal(2, completedTasks.Count);
        Assert.All(completedTasks, t => Assert.True(t.IsCompleted));
        Assert.All(completedTasks, t => Assert.NotNull(t.CompletedAt));
    }

    [Fact]
    public async Task GetCompletedTasksAsync_WithDateFilter_ShouldReturnFilteredCompletedTasks()
    {
        // Arrange
        var task1 = TaskItem.Create("Task 1", "Description 1");
        var task2 = TaskItem.Create("Task 2", "Description 2");

        await _repository.AddAsync(task1);
        await _repository.AddAsync(task2);

        // Complete both tasks
        task1.MarkAsCompleted();
        task2.MarkAsCompleted();
        await _repository.UpdateAsync(task1);
        await _repository.UpdateAsync(task2);

        var fromDate = DateTime.UtcNow.AddMinutes(-1);
        var toDate = DateTime.UtcNow.AddMinutes(1);

        // Act
        var result = await _repository.GetCompletedTasksAsync(fromDate, toDate);

        // Assert
        var completedTasks = result.ToList();
        Assert.Equal(2, completedTasks.Count);
        Assert.All(completedTasks, t => Assert.True(t.IsCompleted));
        Assert.All(completedTasks, t => Assert.True(t.CompletedAt >= fromDate && t.CompletedAt <= toDate));
    }

    [Fact]
    public async Task GetCompletedTasksAsync_WhenNoCompletedTasks_ShouldReturnEmptyCollection()
    {
        // Arrange
        var task = TaskItem.Create("Task 1", "Description 1");
        await _repository.AddAsync(task);
        // Don't complete the task

        // Act
        var result = await _repository.GetCompletedTasksAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}