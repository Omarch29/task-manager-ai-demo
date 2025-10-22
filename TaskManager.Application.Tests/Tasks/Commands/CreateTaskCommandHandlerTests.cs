using AutoMapper;
using Moq;
using TaskManager.Application.Tests.Helpers;
using TaskManager.Application.Tasks.Commands;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Commands;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _mapper = AutoMapperConfig.CreateMapper();
        _handler = new CreateTaskCommandHandler(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsTaskDto()
    {
        // Arrange
        var command = new CreateTaskCommand("Test Title", "Test Description");
        var createdTask = TaskItem.Create("Test Title", "Test Description");
        
        _mockRepository.Setup(x => x.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync(createdTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Title", result.Title);
        Assert.Equal("Test Description", result.Description);
        _mockRepository.Verify(x => x.AddAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidCommand_CallsRepositoryWithCorrectTask()
    {
        // Arrange
        var command = new CreateTaskCommand("Test Title", "Test Description");
        TaskItem? capturedTask = null;
        
        _mockRepository.Setup(x => x.AddAsync(It.IsAny<TaskItem>()))
            .Callback<TaskItem>(task => capturedTask = task)
            .ReturnsAsync((TaskItem task) => task);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedTask);
        Assert.Equal("Test Title", capturedTask.Title);
        Assert.Equal("Test Description", capturedTask.Description);
    }
}