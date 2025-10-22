namespace TaskManager.Application.Tasks.DTOs;

public record CreateTaskDto(
    string Title,
    string Description
);