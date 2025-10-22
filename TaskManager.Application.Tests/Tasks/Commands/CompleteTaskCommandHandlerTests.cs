using AutoMapper;
using Moq;
using TaskManager.Application.Tests.Helpers;
using TaskManager.Application.Tasks.Commands;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Commands;

public class CompleteTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly CompleteTaskCommandHandler _handler;

    public CompleteTaskCommandHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _mapper = AutoMapperConfig.CreateMapper();
        _handler = new CompleteTaskCommandHandler(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidCommand_CompletesTaskAndReturnsDto()
    {
        // Arrange
        var taskId = 1;
        var command = new CompleteTaskCommand(taskId);
        var existingTask = TaskItem.Create("Test Title", "Test Description");
        
        _mockRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);
        _mockRepository.Setup(x => x.UpdateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem task) => task);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsCompleted);
        Assert.NotNull(result.CompletedAt);
        _mockRepository.Verify(x => x.GetByIdAsync(taskId), Times.Once);
        _mockRepository.Verify(x => x.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TaskNotFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var taskId = 999;
        var command = new CompleteTaskCommand(taskId);
        
        _mockRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync((TaskItem?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(command, CancellationToken.None));
        
        Assert.Equal($"Task with ID {taskId} not found", exception.Message);
        _mockRepository.Verify(x => x.GetByIdAsync(taskId), Times.Once);
        _mockRepository.Verify(x => x.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TaskAlreadyCompleted_ThrowsInvalidOperationException()
    {
        // Arrange
        var taskId = 1;
        var command = new CompleteTaskCommand(taskId);
        var existingTask = TaskItem.Create("Test Title", "Test Description");
        
        // Complete the task first
        existingTask.MarkAsCompleted();
        
        _mockRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.Handle(command, CancellationToken.None));
        
        Assert.Equal($"Task with ID {taskId} cannot be completed", exception.Message);
        _mockRepository.Verify(x => x.GetByIdAsync(taskId), Times.Once);
        _mockRepository.Verify(x => x.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ValidCommand_CallsUpdateWithCompletedTask()
    {
        // Arrange
        var taskId = 1;
        var command = new CompleteTaskCommand(taskId);
        var existingTask = TaskItem.Create("Test Title", "Test Description");
        TaskItem? updatedTask = null;
        
        _mockRepository.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);
        _mockRepository.Setup(x => x.UpdateAsync(It.IsAny<TaskItem>()))
            .Callback<TaskItem>(task => updatedTask = task)
            .ReturnsAsync((TaskItem task) => task);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(updatedTask);
        Assert.True(updatedTask.IsCompleted);
        Assert.NotNull(updatedTask.CompletedAt);
    }
}