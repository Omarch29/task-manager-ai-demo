using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TaskManager.Infrastructure.Configuration;

public static class ConfigurationExtensions
{
    public static IServiceCollection AddAiServiceConfiguration(this IServiceCollection services)
    {
        // Register the configuration service
        services.AddScoped<IAiServiceConfigurationService, AiServiceConfigurationService>();
        
        return services;
    }
    
    public static Task ValidateAiServiceConfigurationAsync(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var configService = scope.ServiceProvider.GetRequiredService<IAiServiceConfigurationService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AiServiceConfigurationService>>();
        
        // Log configuration status
        configService.LogConfigurationStatus(logger);
        
        // Validate configuration
        if (!configService.ValidateConfiguration(out var errors))
        {
            logger.LogWarning("AI Service configuration validation failed:");
            foreach (var error in errors)
            {
                logger.LogWarning("- {Error}", error);
            }
            
            logger.LogWarning("AI Service will use fallback mode until configuration is corrected");
        }
        else
        {
            logger.LogInformation("AI Service configuration validation passed");
        }
        
        return Task.CompletedTask;
    }
}