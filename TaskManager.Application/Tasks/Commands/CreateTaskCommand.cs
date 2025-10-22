using MediatR;
using TaskManager.Application.Tasks.DTOs;

namespace TaskManager.Application.Tasks.Commands;

public record CreateTaskCommand(
    string Title,
    string Description
) : IRequest<TaskDto>;