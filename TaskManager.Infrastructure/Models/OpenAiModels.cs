using System.Text.Json.Serialization;

namespace TaskManager.Infrastructure.Models;

public record OpenAiRequest
{
    [JsonPropertyName("model")]
    public string Model { get; init; } = string.Empty;
    
    [JsonPropertyName("messages")]
    public OpenAiMessage[] Messages { get; init; } = Array.Empty<OpenAiMessage>();
    
    [JsonPropertyName("max_tokens")]
    public int MaxTokens { get; init; }
    
    [JsonPropertyName("temperature")]
    public double Temperature { get; init; }
}

public record OpenAiMessage
{
    [JsonPropertyName("role")]
    public string Role { get; init; } = string.Empty;
    
    [JsonPropertyName("content")]
    public string Content { get; init; } = string.Empty;
}

public record OpenAiResponse
{
    [JsonPropertyName("choices")]
    public OpenAiChoice[] Choices { get; init; } = Array.Empty<OpenAiChoice>();
    
    [JsonPropertyName("usage")]
    public OpenAiUsage Usage { get; init; } = new();
    
    [JsonPropertyName("error")]
    public OpenAiError? Error { get; init; }
}

public record OpenAiChoice
{
    [JsonPropertyName("message")]
    public OpenAiMessage Message { get; init; } = new();
    
    [JsonPropertyName("finish_reason")]
    public string FinishReason { get; init; } = string.Empty;
}

public record OpenAiUsage
{
    [JsonPropertyName("prompt_tokens")]
    public int PromptTokens { get; init; }
    
    [JsonPropertyName("completion_tokens")]
    public int CompletionTokens { get; init; }
    
    [JsonPropertyName("total_tokens")]
    public int TotalTokens { get; init; }
}

public record OpenAiError
{
    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;
    
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;
    
    [JsonPropertyName("code")]
    public string? Code { get; init; }
}