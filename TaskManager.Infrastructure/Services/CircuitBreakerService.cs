using Microsoft.Extensions.Logging;

namespace TaskManager.Infrastructure.Services;

public interface ICircuitBreakerService
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> operation, string operationName, CancellationToken cancellationToken = default);
    bool IsCircuitOpen(string operationName);
    void Reset(string operationName);
}

public class CircuitBreakerService : ICircuitBreakerService
{
    private readonly ILogger<CircuitBreakerService> _logger;
    private readonly Dictionary<string, CircuitBreakerState> _circuits = new();
    private readonly object _lock = new();

    public CircuitBreakerService(ILogger<CircuitBreakerService> logger)
    {
        _logger = logger;
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, string operationName, CancellationToken cancellationToken = default)
    {
        var circuit = GetOrCreateCircuit(operationName);

        if (circuit.IsOpen)
        {
            if (DateTime.UtcNow >= circuit.NextAttemptTime)
            {
                // Half-open state: try one request
                _logger.LogInformation("Circuit breaker for {OperationName} entering half-open state", operationName);
                circuit.State = CircuitState.HalfOpen;
            }
            else
            {
                _logger.LogWarning("Circuit breaker for {OperationName} is open. Next attempt at {NextAttempt}", 
                    operationName, circuit.NextAttemptTime);
                throw new InvalidOperationException($"Circuit breaker is open for {operationName}. Service is temporarily unavailable.");
            }
        }

        try
        {
            var result = await operation();
            
            // Success - reset circuit
            if (circuit.State != CircuitState.Closed)
            {
                _logger.LogInformation("Circuit breaker for {OperationName} reset to closed state", operationName);
                circuit.Reset();
            }
            
            return result;
        }
        catch (Exception ex)
        {
            circuit.RecordFailure();
            
            if (circuit.IsOpen)
            {
                _logger.LogError("Circuit breaker for {OperationName} opened due to {FailureCount} consecutive failures", 
                    operationName, circuit.FailureCount);
            }
            
            throw;
        }
    }

    public bool IsCircuitOpen(string operationName)
    {
        var circuit = GetOrCreateCircuit(operationName);
        return circuit.IsOpen;
    }

    public void Reset(string operationName)
    {
        var circuit = GetOrCreateCircuit(operationName);
        circuit.Reset();
        _logger.LogInformation("Circuit breaker for {OperationName} manually reset", operationName);
    }

    private CircuitBreakerState GetOrCreateCircuit(string operationName)
    {
        lock (_lock)
        {
            if (!_circuits.TryGetValue(operationName, out var circuit))
            {
                circuit = new CircuitBreakerState();
                _circuits[operationName] = circuit;
            }
            return circuit;
        }
    }

    private class CircuitBreakerState
    {
        private const int FailureThreshold = 5;
        private static readonly TimeSpan OpenDuration = TimeSpan.FromMinutes(1);

        public CircuitState State { get; set; } = CircuitState.Closed;
        public int FailureCount { get; private set; }
        public DateTime NextAttemptTime { get; private set; }

        public bool IsOpen => State == CircuitState.Open && DateTime.UtcNow < NextAttemptTime;

        public void RecordFailure()
        {
            FailureCount++;
            
            if (FailureCount >= FailureThreshold)
            {
                State = CircuitState.Open;
                NextAttemptTime = DateTime.UtcNow.Add(OpenDuration);
            }
        }

        public void Reset()
        {
            State = CircuitState.Closed;
            FailureCount = 0;
            NextAttemptTime = DateTime.MinValue;
        }
    }

    private enum CircuitState
    {
        Closed,
        Open,
        HalfOpen
    }
}