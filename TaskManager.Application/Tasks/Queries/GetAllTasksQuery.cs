using MediatR;
using TaskManager.Application.Tasks.DTOs;

namespace TaskManager.Application.Tasks.Queries;

public record GetAllTasksQuery : IRequest<IEnumerable<TaskDto>>;