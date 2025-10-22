using MediatR;
using TaskManager.Application.Tasks.DTOs;

namespace TaskManager.Application.Tasks.Queries;

public record GetCompletedTasksQuery(
    DateTime? FromDate = null,
    DateTime? ToDate = null
) : IRequest<IEnumerable<TaskDto>>;