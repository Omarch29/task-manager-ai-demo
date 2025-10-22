using AutoMapper;
using MediatR;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Tasks.Commands;

public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, TaskDto>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public CompleteTaskCommandHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<TaskDto> Handle(CompleteTaskCommand request, CancellationToken cancellationToken)
    {
        // Validate that the task exists
        var task = await _taskRepository.GetByIdAsync(request.TaskId);
        if (task == null)
        {
            throw new InvalidOperationException($"Task with ID {request.TaskId} not found");
        }

        // Validate that the task can be completed
        if (!task.CanBeCompleted())
        {
            throw new InvalidOperationException($"Task with ID {request.TaskId} cannot be completed");
        }

        // Mark the task as completed
        task.MarkAsCompleted();

        // Persist the changes
        var updatedTask = await _taskRepository.UpdateAsync(task);

        // Return the updated task as DTO
        return _mapper.Map<TaskDto>(updatedTask);
    }
}