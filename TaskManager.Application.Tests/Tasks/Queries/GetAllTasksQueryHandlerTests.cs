using AutoMapper;
using Moq;
using TaskManager.Application.Tests.Helpers;
using TaskManager.Application.Tasks.Queries;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Application.Tests.Tasks.Queries;

public class GetAllTasksQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly GetAllTasksQueryHandler _handler;

    public GetAllTasksQueryHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _mapper = AutoMapperConfig.CreateMapper();
        _handler = new GetAllTasksQueryHandler(_mockRepository.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WhenTasksExist_ReturnsTaskDtos()
    {
        // Arrange
        var tasks = new List<TaskItem>
        {
            TaskItem.Create("Task 1", "Description 1"),
            TaskItem.Create("Task 2", "Description 2")
        };
        
        _mockRepository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(tasks);

        var query = new GetAllTasksQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        
        var taskList = result.ToList();
        Assert.Equal("Task 1", taskList[0].Title);
        Assert.Equal("Description 1", taskList[0].Description);
        Assert.Equal("Task 2", taskList[1].Title);
        Assert.Equal("Description 2", taskList[1].Description);
    }

    [Fact]
    public async Task Handle_WhenNoTasksExist_ReturnsEmptyCollection()
    {
        // Arrange
        _mockRepository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<TaskItem>());

        var query = new GetAllTasksQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}