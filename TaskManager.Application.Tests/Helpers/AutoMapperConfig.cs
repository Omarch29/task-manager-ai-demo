using AutoMapper;
using Moq;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Tests.Helpers;

public static class AutoMapperConfig
{
    public static IMapper CreateMapper()
    {
        // Create a simple manual mapper for testing
        var mockMapper = new Mock<IMapper>();
        
        mockMapper.Setup(m => m.Map<TaskDto>(It.IsAny<TaskItem>()))
            .Returns((TaskItem source) => new TaskDto(
                source.Id,
                source.Title,
                source.Description,
                source.CreatedAt,
                source.IsCompleted,
                source.CompletedAt));
                
        mockMapper.Setup(m => m.Map<IEnumerable<TaskDto>>(It.IsAny<IEnumerable<TaskItem>>()))
            .Returns((IEnumerable<TaskItem> source) => source.Select(item => new TaskDto(
                item.Id,
                item.Title,
                item.Description,
                item.CreatedAt,
                item.IsCompleted,
                item.CompletedAt)));
        
        return mockMapper.Object;
    }
}