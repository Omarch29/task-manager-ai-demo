using Microsoft.Extensions.Logging;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Services;

public class AiSummarizationService : IAiSummarizationService
{
    private readonly ILogger<AiSummarizationService> _logger;

    public AiSummarizationService(ILogger<AiSummarizationService> logger)
    {
        _logger = logger;
    }

    public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
    {
        try
        {
            // Simulate AI service call with delay
            await Task.Delay(1000, cancellationToken);
            
            // For now, implement a simple fallback summarization
            // In a real implementation, this would call an external AI service
            return GenerateFallbackSummary(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in fallback AI summarization service");
            // If AI service fails, use fallback logic
            return GenerateFallbackSummary(tasks);
        }
    }

    public async Task<bool> IsServiceAvailableAsync(CancellationToken cancellationToken = default)
    {
        // Fallback service is always available
        await Task.CompletedTask;
        return true;
    }

    public async Task<ServiceHealthStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
        return new ServiceHealthStatus(true, "Fallback");
    }

    private static string GenerateFallbackSummary(IEnumerable<TaskItem> tasks)
    {
        var taskList = tasks.ToList();
        
        if (!taskList.Any())
        {
            return "No tasks available to summarize.";
        }

        var totalTasks = taskList.Count;
        var recentTasks = taskList.Where(t => t.CreatedAt >= DateTime.UtcNow.AddDays(-7)).Count();
        
        var commonWords = taskList
            .SelectMany(t => t.Title.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(word => word.Length > 3)
            .GroupBy(word => word.ToLower())
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => g.Key)
            .ToList();

        var summary = $"Summary: {totalTasks} total tasks, {recentTasks} created in the last week.";
        
        if (commonWords.Any())
        {
            summary += $" Common themes include: {string.Join(", ", commonWords)}.";
        }

        summary += " Note: This is a basic summary as AI services are currently unavailable.";

        return summary;
    }
}