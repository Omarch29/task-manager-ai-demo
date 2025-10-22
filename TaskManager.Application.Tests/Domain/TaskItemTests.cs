using TaskManager.Domain.Entities;
using Xunit;

namespace TaskManager.Application.Tests.Domain;

public class TaskItemTests
{
    [Fact]
    public void Create_WithValidTitleAndDescription_ShouldCreateTaskItem()
    {
        // Arrange
        var title = "Test Task";
        var description = "Test Description";

        // Act
        var task = TaskItem.Create(title, description);

        // Assert
        Assert.NotNull(task);
        Assert.Equal(title, task.Title);
        Assert.Equal(description, task.Description);
        Assert.False(task.IsCompleted);
        Assert.Null(task.CompletedAt);
        Assert.True(task.CreatedAt <= DateTime.UtcNow);
        Assert.True(task.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidTitle_ShouldThrowArgumentException(string? invalidTitle)
    {
        // Arrange
        var description = "Valid Description";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => TaskItem.Create(invalidTitle!, description));
        Assert.Equal("Title cannot be empty (Parameter 'title')", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidDescription_ShouldThrowArgumentException(string? invalidDescription)
    {
        // Arrange
        var title = "Valid Title";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => TaskItem.Create(title, invalidDescription!));
        Assert.Equal("Description cannot be empty (Parameter 'description')", exception.Message);
    }

    [Fact]
    public void Create_WithWhitespaceInTitleAndDescription_ShouldTrimValues()
    {
        // Arrange
        var title = "  Test Task  ";
        var description = "  Test Description  ";

        // Act
        var task = TaskItem.Create(title, description);

        // Assert
        Assert.Equal("Test Task", task.Title);
        Assert.Equal("Test Description", task.Description);
    }

    [Fact]
    public void CanBeCompleted_WhenTaskIsValidAndNotCompleted_ShouldReturnTrue()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");

        // Act
        var canBeCompleted = task.CanBeCompleted();

        // Assert
        Assert.True(canBeCompleted);
    }

    [Fact]
    public void CanBeCompleted_WhenTaskIsAlreadyCompleted_ShouldReturnFalse()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");
        task.MarkAsCompleted();

        // Act
        var canBeCompleted = task.CanBeCompleted();

        // Assert
        Assert.False(canBeCompleted);
    }

    [Fact]
    public void MarkAsCompleted_WhenTaskCanBeCompleted_ShouldCompleteTask()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");
        var beforeCompletion = DateTime.UtcNow;

        // Act
        task.MarkAsCompleted();

        // Assert
        Assert.True(task.IsCompleted);
        Assert.NotNull(task.CompletedAt);
        Assert.True(task.CompletedAt >= beforeCompletion);
        Assert.True(task.CompletedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void MarkAsCompleted_WhenTaskIsAlreadyCompleted_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");
        task.MarkAsCompleted();

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => task.MarkAsCompleted());
        Assert.Equal("Task cannot be completed in its current state", exception.Message);
    }

    [Fact]
    public void IsValid_WhenTaskHasValidTitleAndDescription_ShouldReturnTrue()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");

        // Act
        var isValid = task.IsValid();

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void MarkAsCompleted_SetsCompletionDateToCurrentTime()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");
        var beforeCompletion = DateTime.UtcNow;

        // Act
        task.MarkAsCompleted();
        var afterCompletion = DateTime.UtcNow;

        // Assert
        Assert.True(task.CompletedAt >= beforeCompletion);
        Assert.True(task.CompletedAt <= afterCompletion);
    }

    [Fact]
    public void MarkAsCompleted_WhenCalledMultipleTimes_ShouldThrowOnSecondCall()
    {
        // Arrange
        var task = TaskItem.Create("Test Task", "Test Description");
        task.MarkAsCompleted();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => task.MarkAsCompleted());
    }
}