namespace TaskManager.Application.Tasks.DTOs;

public record TaskDto(
    int Id,
    string Title,
    string Description,
    DateTime CreatedAt
);