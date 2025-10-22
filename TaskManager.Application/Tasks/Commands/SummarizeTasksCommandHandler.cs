using MediatR;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Tasks.Commands;

public class SummarizeTasksCommandHandler : IRequestHandler<SummarizeTasksCommand, string>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IAiSummarizationService _aiSummarizationService;

    public SummarizeTasksCommandHandler(
        ITaskRepository taskRepository,
        IAiSummarizationService aiSummarizationService)
    {
        _taskRepository = taskRepository;
        _aiSummarizationService = aiSummarizationService;
    }

    public async Task<string> Handle(SummarizeTasksCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var tasks = await _taskRepository.GetAllAsync();
            
            if (!tasks.Any())
            {
                return "No tasks available to summarize.";
            }

            return await _aiSummarizationService.SummarizeTasksAsync(tasks, cancellationToken);
        }
        catch (Exception)
        {
            // Fallback logic when AI service fails
            var tasks = await _taskRepository.GetAllAsync();
            
            if (!tasks.Any())
            {
                return "No tasks available to summarize.";
            }

            var taskCount = tasks.Count();
            var recentTasksCount = tasks.Count(t => t.CreatedAt >= DateTime.UtcNow.AddDays(-7));
            
            return $"Summary (AI service unavailable): You have {taskCount} total tasks. " +
                   $"{recentTasksCount} tasks were created in the last 7 days. " +
                   $"Most recent task: '{tasks.OrderByDescending(t => t.CreatedAt).First().Title}'.";
        }
    }
}