using TaskManager.Application.Tasks.Commands;
using TaskManager.Application.Tasks.Validators;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Validators;

public class CompleteTaskCommandValidatorTests
{
    private readonly CompleteTaskCommandValidator _validator;

    public CompleteTaskCommandValidatorTests()
    {
        _validator = new CompleteTaskCommandValidator();
    }

    [Fact]
    public void Validate_ValidTaskId_ReturnsValid()
    {
        // Arrange
        var command = new CompleteTaskCommand(1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_InvalidTaskId_ReturnsInvalid(int taskId)
    {
        // Arrange
        var command = new CompleteTaskCommand(taskId);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Equal("Task ID must be greater than 0", result.Errors[0].ErrorMessage);
    }
}