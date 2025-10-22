using FluentValidation;
using TaskManager.Application.Tasks.Commands;
using TaskManager.Application.Tasks.Validators;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Validators;

public class CreateTaskCommandValidatorTests
{
    private readonly CreateTaskCommandValidator _validator;

    public CreateTaskCommandValidatorTests()
    {
        _validator = new CreateTaskCommandValidator();
    }

    [Fact]
    public async Task Should_Have_Error_When_Title_Is_Empty()
    {
        // Arrange
        var command = new CreateTaskCommand("", "Valid Description");

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title is required");
    }

    [Fact]
    public async Task Should_Have_Error_When_Title_Exceeds_MaxLength()
    {
        // Arrange
        var longTitle = new string('a', 201); // 201 characters
        var command = new CreateTaskCommand(longTitle, "Valid Description");

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title cannot exceed 200 characters");
    }

    [Fact]
    public async Task Should_Have_Error_When_Description_Is_Empty()
    {
        // Arrange
        var command = new CreateTaskCommand("Valid Title", "");

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Description" && e.ErrorMessage == "Description is required");
    }

    [Fact]
    public async Task Should_Have_Error_When_Description_Exceeds_MaxLength()
    {
        // Arrange
        var longDescription = new string('a', 1001); // 1001 characters
        var command = new CreateTaskCommand("Valid Title", longDescription);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Description" && e.ErrorMessage == "Description cannot exceed 1000 characters");
    }

    [Fact]
    public async Task Should_Not_Have_Error_When_Command_Is_Valid()
    {
        // Arrange
        var command = new CreateTaskCommand("Valid Title", "Valid Description");

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Should_Not_Have_Error_When_Title_Is_At_MaxLength()
    {
        // Arrange
        var maxLengthTitle = new string('a', 200); // Exactly 200 characters
        var command = new CreateTaskCommand(maxLengthTitle, "Valid Description");

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Should_Not_Have_Error_When_Description_Is_At_MaxLength()
    {
        // Arrange
        var maxLengthDescription = new string('a', 1000); // Exactly 1000 characters
        var command = new CreateTaskCommand("Valid Title", maxLengthDescription);

        // Act
        var result = await _validator.ValidateAsync(command);

        // Assert
        Assert.True(result.IsValid);
    }
}