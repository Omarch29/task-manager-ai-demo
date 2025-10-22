using MediatR;

namespace TaskManager.Application.Tasks.Commands;

public record SummarizeTasksCommand : IRequest<string>;