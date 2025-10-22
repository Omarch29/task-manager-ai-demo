using System.ComponentModel.DataAnnotations;

namespace TaskManager.Infrastructure.Configuration;

public class AiServiceOptions
{
    public const string SectionName = "AiService";
    
    [Required]
    public string Provider { get; set; } = "OpenAI";
    
    [Required]
    public string ApiKey { get; set; } = string.Empty;
    
    [Required]
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";
    
    [Required]
    public string Model { get; set; } = "gpt-3.5-turbo";
    
    [Range(1, 4000)]
    public int MaxTokens { get; set; } = 150;
    
    [Range(0.0, 2.0)]
    public double Temperature { get; set; } = 0.7;
    
    [Range(1, 300)]
    public int TimeoutSeconds { get; set; } = 30;
    
    [Range(0, 10)]
    public int MaxRetries { get; set; } = 3;
    
    public bool EnableFallback { get; set; } = true;
    
    // Alternative service configuration
    public string? AlternativeProvider { get; set; }
    public string? AlternativeApiKey { get; set; }
    public string? AlternativeBaseUrl { get; set; }
    
    // Validation method
    public bool IsValid(out List<string> errors)
    {
        errors = new List<string>();
        
        if (string.IsNullOrWhiteSpace(Provider))
            errors.Add("Provider is required");
            
        if (string.IsNullOrWhiteSpace(ApiKey))
            errors.Add("ApiKey is required");
            
        if (string.IsNullOrWhiteSpace(BaseUrl))
            errors.Add("BaseUrl is required");
            
        if (string.IsNullOrWhiteSpace(Model))
            errors.Add("Model is required");
            
        if (MaxTokens <= 0 || MaxTokens > 4000)
            errors.Add("MaxTokens must be between 1 and 4000");
            
        if (Temperature < 0.0 || Temperature > 2.0)
            errors.Add("Temperature must be between 0.0 and 2.0");
            
        if (TimeoutSeconds <= 0 || TimeoutSeconds > 300)
            errors.Add("TimeoutSeconds must be between 1 and 300");
            
        if (MaxRetries < 0 || MaxRetries > 10)
            errors.Add("MaxRetries must be between 0 and 10");
        
        return !errors.Any();
    }
}