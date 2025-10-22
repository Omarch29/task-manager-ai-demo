using Microsoft.Extensions.Options;

namespace TaskManager.Infrastructure.Configuration;

public class AiServiceConfigurationValidator : IValidateOptions<AiServiceOptions>
{
    public ValidateOptionsResult Validate(string? name, AiServiceOptions options)
    {
        if (options.IsValid(out var errors))
        {
            return ValidateOptionsResult.Success;
        }
        
        var errorMessage = string.Join("; ", errors);
        return ValidateOptionsResult.Fail($"AI Service configuration validation failed: {errorMessage}");
    }
}