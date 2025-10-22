using AutoMapper;
using Moq;
using TaskManager.Application.Tests.Helpers;
using TaskManager.Application.Tasks.Queries;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Queries;

public class GetCompletedTasksQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly GetCompletedTasksQueryHandler _handler;

    public GetCompletedTasksQueryHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _mapper = AutoMapperConfig.CreateMapper();
        _handler = new GetCompletedTasksQueryHandler(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WhenCompletedTasksExist_ReturnsCompletedTaskDtos()
    {
        // Arrange
        var task1 = TaskItem.Create("Completed Task 1", "Description 1");
        var task2 = TaskItem.Create("Completed Task 2", "Description 2");
        task1.MarkAsCompleted();
        task2.MarkAsCompleted();

        var completedTasks = new List<TaskItem> { task1, task2 };
        
        _mockRepository.Setup(x => x.GetCompletedTasksAsync(null, null))
            .ReturnsAsync(completedTasks);

        var query = new GetCompletedTasksQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        
        var taskList = result.ToList();
        Assert.True(taskList.All(t => t.IsCompleted));
        Assert.True(taskList.All(t => t.CompletedAt.HasValue));
        Assert.Equal("Completed Task 1", taskList[0].Title);
        Assert.Equal("Completed Task 2", taskList[1].Title);
    }

    [Fact]
    public async Task Handle_WhenNoCompletedTasksExist_ReturnsEmptyCollection()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetCompletedTasksAsync(null, null))
            .ReturnsAsync(new List<TaskItem>());

        var query = new GetCompletedTasksQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_WithDateFilters_PassesFiltersToRepository()
    {
        // Arrange
        var fromDate = DateTime.UtcNow.AddDays(-7);
        var toDate = DateTime.UtcNow.AddDays(-1);
        
        _mockRepository.Setup(x => x.GetCompletedTasksAsync(fromDate, toDate))
            .ReturnsAsync(new List<TaskItem>());

        var query = new GetCompletedTasksQuery(fromDate, toDate);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mockRepository.Verify(x => x.GetCompletedTasksAsync(fromDate, toDate), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenFromDateIsGreaterThanToDate_ThrowsArgumentException()
    {
        // Arrange
        var fromDate = DateTime.UtcNow.AddDays(-1);
        var toDate = DateTime.UtcNow.AddDays(-7);
        
        var query = new GetCompletedTasksQuery(fromDate, toDate);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _handler.Handle(query, CancellationToken.None));
        
        Assert.Equal("FromDate cannot be greater than ToDate", exception.Message);
    }

    [Fact]
    public async Task Handle_WhenFromDateIsInFuture_ThrowsArgumentException()
    {
        // Arrange
        var fromDate = DateTime.UtcNow.AddDays(1);
        
        var query = new GetCompletedTasksQuery(fromDate);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _handler.Handle(query, CancellationToken.None));
        
        Assert.Equal("FromDate cannot be in the future", exception.Message);
    }

    [Fact]
    public async Task Handle_WhenToDateIsInFuture_ThrowsArgumentException()
    {
        // Arrange
        var toDate = DateTime.UtcNow.AddDays(1);
        
        var query = new GetCompletedTasksQuery(null, toDate);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _handler.Handle(query, CancellationToken.None));
        
        Assert.Equal("ToDate cannot be in the future", exception.Message);
    }

    [Fact]
    public async Task Handle_WithValidDateRange_ReturnsFilteredResults()
    {
        // Arrange
        var fromDate = DateTime.UtcNow.AddDays(-7);
        var toDate = DateTime.UtcNow.AddDays(-1);
        
        var task = TaskItem.Create("Filtered Task", "Description");
        task.MarkAsCompleted();
        
        _mockRepository.Setup(x => x.GetCompletedTasksAsync(fromDate, toDate))
            .ReturnsAsync(new List<TaskItem> { task });

        var query = new GetCompletedTasksQuery(fromDate, toDate);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Filtered Task", result.First().Title);
        Assert.True(result.First().IsCompleted);
    }
}