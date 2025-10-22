using AutoMapper;
using MediatR;
using TaskManager.Application.Tasks.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Tasks.Queries;

public class GetCompletedTasksQueryHandler : IRequestHandler<GetCompletedTasksQuery, IEnumerable<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public GetCompletedTasksQueryHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TaskDto>> Handle(GetCompletedTasksQuery request, CancellationToken cancellationToken)
    {
        // Validate date range
        if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
        {
            throw new ArgumentException("FromDate cannot be greater than ToDate");
        }

        // Validate that dates are not in the future
        var now = DateTime.UtcNow;
        if (request.FromDate.HasValue && request.FromDate > now)
        {
            throw new ArgumentException("FromDate cannot be in the future");
        }

        if (request.ToDate.HasValue && request.ToDate > now)
        {
            throw new ArgumentException("ToDate cannot be in the future");
        }

        var completedTasks = await _taskRepository.GetCompletedTasksAsync(request.FromDate, request.ToDate);
        return _mapper.Map<IEnumerable<TaskDto>>(completedTasks);
    }
}