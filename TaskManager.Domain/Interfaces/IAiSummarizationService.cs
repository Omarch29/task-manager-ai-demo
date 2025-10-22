using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

public interface IAiSummarizationService
{
    Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default);
    Task<bool> IsServiceAvailableAsync(CancellationToken cancellationToken = default);
    Task<ServiceHealthStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default);
}

public record ServiceHealthStatus(bool IsHealthy, string Provider, string? ErrorMessage = null);