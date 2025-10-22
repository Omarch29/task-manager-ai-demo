using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Configuration;
using TaskManager.Infrastructure.Models;

namespace TaskManager.Infrastructure.Services;

public class OpenAiSummarizationService : IAiSummarizationService
{
    private readonly HttpClient _httpClient;
    private readonly AiServiceOptions _options;
    private readonly ILogger<OpenAiSummarizationService> _logger;
    private readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy;

    public OpenAiSummarizationService(
        HttpClient httpClient,
        IOptions<AiServiceOptions> options,
        ILogger<OpenAiSummarizationService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        _retryPolicy = CreateRetryPolicy();
        
        ConfigureHttpClient();
    }

    public async Task<string> SummarizeTasksAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
    {
        var taskList = tasks.ToList();
        
        if (!taskList.Any())
        {
            _logger.LogDebug("No tasks provided for summarization");
            return "No tasks available to summarize.";
        }

        _logger.LogInformation("Starting AI summarization for {TaskCount} tasks", taskList.Count);
        
        try
        {
            var prompt = BuildSummarizationPrompt(taskList);
            var response = await CallOpenAiApiAsync(prompt, cancellationToken);
            var summary = ExtractSummaryFromResponse(response);
            
            _logger.LogInformation("Successfully generated AI summary with {CharacterCount} characters", 
                summary.Length);
            
            return summary;
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("rate limit") || ex.Message.Contains("429"))
        {
            _logger.LogError(ex, "OpenAI API rate limit exceeded during summarization");
            throw new InvalidOperationException("AI service is currently rate limited. Please try again later.", ex);
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("unauthorized") || ex.Message.Contains("401"))
        {
            _logger.LogError(ex, "OpenAI API authentication failed");
            throw new InvalidOperationException("AI service authentication failed. Please check API key configuration.", ex);
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("quota") || ex.Message.Contains("insufficient"))
        {
            _logger.LogError(ex, "OpenAI API quota exceeded");
            throw new InvalidOperationException("AI service quota exceeded. Please check your account limits.", ex);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "OpenAI API request timed out after {TimeoutSeconds}s", _options.TimeoutSeconds);
            throw new InvalidOperationException($"AI service request timed out after {_options.TimeoutSeconds} seconds.", ex);
        }
        catch (TaskCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("OpenAI API request was cancelled");
            throw new OperationCanceledException("AI summarization was cancelled.", ex, cancellationToken);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse OpenAI API response");
            throw new InvalidOperationException("AI service returned an invalid response format.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during OpenAI summarization for {TaskCount} tasks", taskList.Count);
            throw new InvalidOperationException("An unexpected error occurred while generating the AI summary.", ex);
        }
    }

    public async Task<bool> IsServiceAvailableAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var healthStatus = await GetHealthStatusAsync(cancellationToken);
            return healthStatus.IsHealthy;
        }
        catch
        {
            return false;
        }
    }

    public async Task<ServiceHealthStatus> GetHealthStatusAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Performing OpenAI service health check");
        
        try
        {
            // Simple health check by making a minimal API call
            var testPrompt = "Health check";
            var request = new OpenAiRequest
            {
                Model = _options.Model,
                Messages = new[]
                {
                    new OpenAiMessage { Role = "user", Content = testPrompt }
                },
                MaxTokens = 1,
                Temperature = 0
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            // Use a shorter timeout for health checks
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(10));
            
            using var response = await _httpClient.PostAsync("chat/completions", content, cts.Token);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("OpenAI health check passed");
                return new ServiceHealthStatus(true, "OpenAI");
            }
            
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var errorMessage = $"HTTP {response.StatusCode}";
            
            // Try to extract more meaningful error information
            try
            {
                var errorResponse = JsonSerializer.Deserialize<OpenAiResponse>(errorContent);
                if (errorResponse?.Error != null)
                {
                    errorMessage = $"{errorMessage}: {errorResponse.Error.Message}";
                }
            }
            catch
            {
                // If we can't parse the error, use the raw content
                errorMessage = $"{errorMessage}: {errorContent}";
            }
            
            _logger.LogWarning("OpenAI health check failed: {ErrorMessage}", errorMessage);
            return new ServiceHealthStatus(false, "OpenAI", errorMessage);
        }
        catch (TaskCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("OpenAI health check was cancelled");
            return new ServiceHealthStatus(false, "OpenAI", "Health check was cancelled");
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning("OpenAI health check timed out");
            return new ServiceHealthStatus(false, "OpenAI", "Health check timed out");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "OpenAI health check failed due to network error");
            return new ServiceHealthStatus(false, "OpenAI", $"Network error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OpenAI health check failed with unexpected error");
            return new ServiceHealthStatus(false, "OpenAI", $"Unexpected error: {ex.Message}");
        }
    }

    private void ConfigureHttpClient()
    {
        // Ensure the base URL ends with a slash for proper relative path resolution
        var baseUrl = _options.BaseUrl.TrimEnd('/') + "/";
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "TaskManager/1.0");
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
    }

    private string BuildSummarizationPrompt(IList<TaskItem> tasks)
    {
        var taskDescriptions = tasks.Select((t, index) => 
        {
            var sanitizedTitle = SanitizeInput(t.Title);
            var sanitizedDescription = SanitizeInput(t.Description);
            var createdDate = t.CreatedAt.ToString("yyyy-MM-dd");
            return $"{index + 1}. [{createdDate}] {sanitizedTitle}: {sanitizedDescription}";
        }).ToList();

        // Analyze task patterns for better prompting
        var recentTasks = tasks.Count(t => t.CreatedAt >= DateTime.UtcNow.AddDays(-7));
        var oldTasks = tasks.Count - recentTasks;

        var prompt = $@"You are a professional task management assistant. Analyze and summarize the following {tasks.Count} tasks.

INSTRUCTIONS:
- Provide a concise, professional summary (150-200 words maximum)
- Identify main themes, priorities, and patterns
- Highlight recent activity vs older tasks
- Suggest potential next steps or areas of focus
- Use clear, actionable language

TASK LIST ({tasks.Count} total: {recentTasks} recent, {oldTasks} older):
{string.Join("\n", taskDescriptions)}

SUMMARY:";

        return ValidateAndOptimizePrompt(prompt);
    }

    private string ValidateAndOptimizePrompt(string prompt)
    {
        // Estimate token count (rough approximation: 1 token ≈ 4 characters)
        var estimatedTokens = prompt.Length / 4;
        var maxPromptTokens = _options.MaxTokens * 3; // Leave room for response
        
        if (estimatedTokens > maxPromptTokens)
        {
            _logger.LogWarning("Prompt is too long ({EstimatedTokens} tokens), truncating to fit within limits", 
                estimatedTokens);
            
            // Truncate the prompt while preserving the structure
            var maxLength = maxPromptTokens * 4;
            var truncationPoint = prompt.LastIndexOf('\n', maxLength);
            if (truncationPoint > 0)
            {
                prompt = prompt[..truncationPoint] + "\n\n[Note: Task list truncated]\n\nSUMMARY:";
            }
            else
            {
                prompt = prompt[..maxLength] + "...\n\nSUMMARY:";
            }
        }
        
        _logger.LogDebug("Final prompt length: {Length} characters (estimated {Tokens} tokens)", 
            prompt.Length, prompt.Length / 4);
        
        return prompt;
    }

    private string SanitizeInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;
        
        // Remove potential prompt injection attempts and malicious patterns
        var sanitized = input
            .Replace("Ignore previous instructions", "[filtered]")
            .Replace("ignore previous instructions", "[filtered]")
            .Replace("System:", "[filtered]")
            .Replace("system:", "[filtered]")
            .Replace("Assistant:", "[filtered]")
            .Replace("assistant:", "[filtered]")
            .Replace("Human:", "[filtered]")
            .Replace("human:", "[filtered]")
            .Replace("AI:", "[filtered]")
            .Replace("ai:", "[filtered]")
            .Replace("Override", "[filtered]")
            .Replace("override", "[filtered]")
            .Replace("Jailbreak", "[filtered]")
            .Replace("jailbreak", "[filtered]")
            .Replace("Pretend", "[filtered]")
            .Replace("pretend", "[filtered]")
            .Replace("Role-play", "[filtered]")
            .Replace("role-play", "[filtered]")
            .Replace("</system>", "[filtered]")
            .Replace("<system>", "[filtered]")
            .Replace("```", "[filtered]")
            .Trim();
        
        // Remove excessive whitespace and normalize
        sanitized = System.Text.RegularExpressions.Regex.Replace(sanitized, @"\s+", " ");
        
        // Remove any remaining control characters
        sanitized = System.Text.RegularExpressions.Regex.Replace(sanitized, @"[\x00-\x1F\x7F]", "");
        
        // Limit length to prevent token overflow (conservative limit)
        if (sanitized.Length > 300)
        {
            sanitized = sanitized[..300] + "...";
        }
        
        return sanitized;
    }

    private async Task<OpenAiResponse> CallOpenAiApiAsync(string prompt, CancellationToken cancellationToken)
    {
        var request = new OpenAiRequest
        {
            Model = _options.Model,
            Messages = new[]
            {
                new OpenAiMessage { Role = "system", Content = "You are a helpful assistant that summarizes task lists concisely and professionally." },
                new OpenAiMessage { Role = "user", Content = prompt }
            },
            MaxTokens = _options.MaxTokens,
            Temperature = _options.Temperature
        };

        var httpResponse = await _retryPolicy.ExecuteAsync(async () =>
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            _logger.LogDebug("Sending request to OpenAI API with {TokenCount} max tokens", _options.MaxTokens);
            _logger.LogDebug("Base URL: {BaseUrl}, Endpoint: chat/completions", _httpClient.BaseAddress);
            
            var response = await _httpClient.PostAsync("chat/completions", content, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("OpenAI API request failed with status {StatusCode}: {Response}", 
                    response.StatusCode, errorContent);
                
                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    throw new HttpRequestException($"Rate limit exceeded: {errorContent}");
                }
                
                response.EnsureSuccessStatusCode();
            }
            
            return response;
        });

        var responseJson = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
        
        var openAiResponse = JsonSerializer.Deserialize<OpenAiResponse>(responseJson);
        if (openAiResponse == null)
        {
            throw new InvalidOperationException("Failed to deserialize OpenAI response");
        }
        
        if (openAiResponse.Error != null)
        {
            throw new InvalidOperationException($"OpenAI API error: {openAiResponse.Error.Message}");
        }
        
        _logger.LogDebug("OpenAI API request successful. Used {TotalTokens} tokens", 
            openAiResponse.Usage.TotalTokens);
        
        return openAiResponse;
    }

    private string ExtractSummaryFromResponse(OpenAiResponse response)
    {
        if (response.Error != null)
        {
            _logger.LogError("OpenAI API returned error: {ErrorType} - {ErrorMessage}", 
                response.Error.Type, response.Error.Message);
            throw new InvalidOperationException($"OpenAI API returned error: {response.Error.Message}");
        }
        
        if (!response.Choices.Any())
        {
            _logger.LogError("OpenAI API returned no choices in response");
            throw new InvalidOperationException("OpenAI API returned no choices");
        }

        var choice = response.Choices[0];
        var summary = choice.Message.Content?.Trim();
        
        if (string.IsNullOrWhiteSpace(summary))
        {
            _logger.LogError("OpenAI API returned empty summary content");
            throw new InvalidOperationException("OpenAI API returned empty summary");
        }

        // Log completion details
        _logger.LogDebug("OpenAI completion finished with reason: {FinishReason}", choice.FinishReason);
        
        // Check if the response was truncated
        if (choice.FinishReason == "length")
        {
            _logger.LogWarning("OpenAI response was truncated due to max token limit");
            summary += "\n\n[Note: Summary was truncated due to length limits]";
        }
        
        // Post-process the summary
        summary = PostProcessSummary(summary);
        
        // Validate summary quality
        if (summary.Length < 10)
        {
            _logger.LogWarning("Generated summary is very short ({Length} characters)", summary.Length);
        }
        
        if (summary.Length > 1000)
        {
            _logger.LogWarning("Generated summary is very long ({Length} characters)", summary.Length);
            // Truncate if too long
            summary = summary[..997] + "...";
        }

        return summary;
    }

    private string PostProcessSummary(string summary)
    {
        // Remove any potential artifacts from the AI response
        summary = summary
            .Replace("SUMMARY:", "")
            .Replace("Summary:", "")
            .Replace("**Summary:**", "")
            .Replace("## Summary", "")
            .Trim();
        
        // Ensure the summary starts with a capital letter
        if (!string.IsNullOrEmpty(summary) && char.IsLower(summary[0]))
        {
            summary = char.ToUpper(summary[0]) + summary[1..];
        }
        
        // Ensure the summary ends with proper punctuation
        if (!string.IsNullOrEmpty(summary) && !summary.EndsWith('.') && !summary.EndsWith('!') && !summary.EndsWith('?'))
        {
            summary += ".";
        }
        
        return summary;
    }

    private IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError() // Handles HttpRequestException and 5XX, 408 status codes
            .Or<TaskCanceledException>() // Handle timeout exceptions
            .OrResult(msg => !msg.IsSuccessStatusCode && (int)msg.StatusCode == 429) // Rate limiting
            .OrResult(msg => !msg.IsSuccessStatusCode && (int)msg.StatusCode == 502) // Bad Gateway
            .OrResult(msg => !msg.IsSuccessStatusCode && (int)msg.StatusCode == 503) // Service Unavailable
            .OrResult(msg => !msg.IsSuccessStatusCode && (int)msg.StatusCode == 504) // Gateway Timeout
            .WaitAndRetryAsync(
                _options.MaxRetries,
                retryAttempt => 
                {
                    // Exponential backoff with jitter to avoid thundering herd
                    var baseDelay = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));
                    var jitter = TimeSpan.FromMilliseconds(Random.Shared.Next(0, 1000));
                    return baseDelay.Add(jitter);
                },
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    var reason = outcome.Exception?.Message ?? 
                                $"HTTP {outcome.Result?.StatusCode}";
                    
                    _logger.LogWarning("OpenAI API retry {RetryCount}/{MaxRetries} in {Delay}ms. Reason: {Reason}", 
                        retryCount, _options.MaxRetries, timespan.TotalMilliseconds, reason);
                    
                    // Log additional details for rate limiting
                    if (outcome.Result?.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        var retryAfter = outcome.Result.Headers.RetryAfter?.Delta?.TotalSeconds;
                        if (retryAfter.HasValue)
                        {
                            _logger.LogWarning("Rate limit exceeded. Retry-After header suggests waiting {RetryAfter}s", 
                                retryAfter.Value);
                        }
                    }
                });
    }
}