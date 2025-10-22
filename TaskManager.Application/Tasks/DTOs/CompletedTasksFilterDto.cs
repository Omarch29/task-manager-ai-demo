namespace TaskManager.Application.Tasks.DTOs;

public record CompletedTasksFilterDto(
    DateTime? FromDate,
    DateTime? ToDate
);