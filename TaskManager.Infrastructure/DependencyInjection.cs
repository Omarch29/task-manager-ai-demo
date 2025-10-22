using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Configuration;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Infrastructure.Services;

namespace TaskManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add Entity Framework (skip if in test environment or already registered)
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (environment != "Testing" && !services.Any(x => x.ServiceType == typeof(DbContextOptions<TaskDbContext>)))
        {
            services.AddDbContext<TaskDbContext>(options =>
            {
                // Use SQLite database for development with migrations support
                // In production, you would use a real database connection string
                var connectionString = configuration.GetConnectionString("DefaultConnection") 
                    ?? "Data Source=taskmanager.db";
                options.UseSqlite(connectionString);
            });
        }

        // Register repositories
        services.AddScoped<ITaskRepository, TaskRepository>();

        // Register AI service configuration
        services.Configure<AiServiceOptions>(configuration.GetSection(AiServiceOptions.SectionName));
        services.AddAiServiceConfiguration();

        // Register HTTP client for OpenAI service
        services.AddHttpClient<OpenAiSummarizationService>();

        // Register services
        services.AddScoped<IAiSummarizationService, OpenAiSummarizationService>();

        return services;
    }
}