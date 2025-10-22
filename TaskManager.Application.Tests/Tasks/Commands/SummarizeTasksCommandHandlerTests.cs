using Moq;
using TaskManager.Application.Tasks.Commands;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Commands;

public class SummarizeTasksCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly Mock<IAiSummarizationService> _mockAiService;
    private readonly SummarizeTasksCommandHandler _handler;

    public SummarizeTasksCommandHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _mockAiService = new Mock<IAiSummarizationService>();
        _handler = new SummarizeTasksCommandHandler(_mockRepository.Object, _mockAiService.Object);
    }

    [Fact]
    public async Task Handle_WhenTasksExistAndAiServiceWorks_ReturnsAiSummary()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            TaskItem.Create("Task 1", "Description 1"),
            TaskItem.Create("Task 2", "Description 2")
        };
        
        _mockRepository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(tasks);
        
        _mockAiService.Setup(x => x.SummarizeTasksAsync(It.IsAny<IEnumerable<TaskItem>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("AI generated summary");

        var command = new SummarizeTasksCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("AI generated summary", result);
        _mockAiService.Verify(x => x.SummarizeTasksAsync(tasks, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoTasksExist_ReturnsNoTasksMessage()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<TaskItem>());

        var command = new SummarizeTasksCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("No tasks available to summarize.", result);
        _mockAiService.Verify(x => x.SummarizeTasksAsync(It.IsAny<IEnumerable<TaskItem>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenAiServiceFails_ReturnsFallbackSummary()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            TaskItem.Create("Task 1", "Description 1"),
            TaskItem.Create("Task 2", "Description 2")
        };
        
        _mockRepository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(tasks);
        
        _mockAiService.Setup(x => x.SummarizeTasksAsync(It.IsAny<IEnumerable<TaskItem>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("AI service unavailable"));

        var command = new SummarizeTasksCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Contains("Summary (AI service unavailable)", result);
        Assert.Contains("2 total tasks", result);
        Assert.Contains("'Task", result); // Check for task title in the summary
    }

    [Fact]
    public async Task Handle_WhenAiServiceFailsAndNoTasks_ReturnsNoTasksMessage()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<TaskItem>());
        
        _mockAiService.Setup(x => x.SummarizeTasksAsync(It.IsAny<IEnumerable<TaskItem>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("AI service unavailable"));

        var command = new SummarizeTasksCommand();

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("No tasks available to summarize.", result);
    }
}