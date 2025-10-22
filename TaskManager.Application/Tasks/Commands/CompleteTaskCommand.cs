using MediatR;
using TaskManager.Application.Tasks.DTOs;

namespace TaskManager.Application.Tasks.Commands;

public record CompleteTaskCommand(int TaskId) : IRequest<TaskDto>;