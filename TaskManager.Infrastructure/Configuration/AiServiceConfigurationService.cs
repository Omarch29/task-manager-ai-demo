using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TaskManager.Infrastructure.Configuration;

public interface IAiServiceConfigurationService
{
    AiServiceOptions GetConfiguration();
    bool ValidateConfiguration(out List<string> errors);
    void LogConfigurationStatus(ILogger logger);
}

public class AiServiceConfigurationService : IAiServiceConfigurationService
{
    private readonly AiServiceOptions _options;
    private readonly IConfiguration _configuration;

    public AiServiceConfigurationService(IOptions<AiServiceOptions> options, IConfiguration configuration)
    {
        _options = options.Value;
        _configuration = configuration;
    }

    public AiServiceOptions GetConfiguration()
    {
        return _options;
    }

    public bool ValidateConfiguration(out List<string> errors)
    {
        errors = new List<string>();

        // Validate basic configuration
        if (!_options.IsValid(out var configErrors))
        {
            errors.AddRange(configErrors);
        }

        // Additional validation for API keys
        if (string.IsNullOrWhiteSpace(_options.ApiKey) || _options.ApiKey == "your-openai-api-key-here")
        {
            errors.Add("Primary API key is not configured. Please set AiService:ApiKey in user secrets (development) or environment variables (production)");
        }

        // Validate alternative API key if alternative provider is configured
        if (!string.IsNullOrWhiteSpace(_options.AlternativeProvider) && 
            (string.IsNullOrWhiteSpace(_options.AlternativeApiKey) || _options.AlternativeApiKey == "your-huggingface-api-key-here"))
        {
            errors.Add("Alternative API key is not configured. Please set AiService:AlternativeApiKey in user secrets (development) or environment variables (production)");
        }

        return !errors.Any();
    }

    public void LogConfigurationStatus(ILogger logger)
    {
        logger.LogInformation("AI Service Configuration Status:");
        logger.LogInformation("Provider: {Provider}", _options.Provider);
        logger.LogInformation("Model: {Model}", _options.Model);
        logger.LogInformation("Max Tokens: {MaxTokens}", _options.MaxTokens);
        logger.LogInformation("Temperature: {Temperature}", _options.Temperature);
        logger.LogInformation("Timeout: {TimeoutSeconds}s", _options.TimeoutSeconds);
        logger.LogInformation("Max Retries: {MaxRetries}", _options.MaxRetries);
        logger.LogInformation("Fallback Enabled: {EnableFallback}", _options.EnableFallback);
        
        // Log API key status without exposing the actual keys
        var primaryKeyStatus = !string.IsNullOrWhiteSpace(_options.ApiKey) && _options.ApiKey != "your-openai-api-key-here" 
            ? "Configured" : "Not Configured";
        logger.LogInformation("Primary API Key: {Status}", primaryKeyStatus);
        
        if (!string.IsNullOrWhiteSpace(_options.AlternativeProvider))
        {
            logger.LogInformation("Alternative Provider: {AlternativeProvider}", _options.AlternativeProvider);
            var altKeyStatus = !string.IsNullOrWhiteSpace(_options.AlternativeApiKey) && _options.AlternativeApiKey != "your-huggingface-api-key-here"
                ? "Configured" : "Not Configured";
            logger.LogInformation("Alternative API Key: {Status}", altKeyStatus);
        }
    }
}