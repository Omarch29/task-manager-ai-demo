using Microsoft.Extensions.Logging;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Data;

public static class TaskSeeder
{
    public static async Task SeedAsync(TaskDbContext context, ILogger logger)
    {
        try
        {
            // Check if database already has data
            if (context.Tasks.Any())
            {
                logger.LogInformation("Database already contains task data. Skipping seeding.");
                return;
            }

            logger.LogInformation("Seeding database with sample tasks...");

            var sampleTasks = new[]
            {
                TaskItem.Create(
                    "Setup Development Environment",
                    "Configure the development environment with all necessary tools, IDEs, and dependencies for the project."
                ),
                TaskItem.Create(
                    "Design Database Schema",
                    "Create a comprehensive database schema that supports all application requirements including user management, task tracking, and reporting."
                ),
                TaskItem.Create(
                    "Implement User Authentication",
                    "Develop a secure user authentication system with login, registration, password reset, and session management capabilities."
                ),
                TaskItem.Create(
                    "Create API Documentation",
                    "Write comprehensive API documentation including endpoint descriptions, request/response examples, and authentication requirements."
                ),
                TaskItem.Create(
                    "Setup Continuous Integration",
                    "Configure CI/CD pipeline with automated testing, code quality checks, and deployment to staging environment."
                ),
                TaskItem.Create(
                    "Implement Real-time Notifications",
                    "Add real-time notification system using WebSockets to keep users informed of important updates and changes."
                ),
                TaskItem.Create(
                    "Performance Optimization",
                    "Analyze and optimize application performance including database queries, API response times, and frontend rendering."
                ),
                TaskItem.Create(
                    "Security Audit",
                    "Conduct comprehensive security audit to identify and fix potential vulnerabilities in authentication, authorization, and data handling."
                ),
                TaskItem.Create(
                    "User Interface Testing",
                    "Perform thorough testing of user interface across different browsers, devices, and screen sizes to ensure consistent experience."
                ),
                TaskItem.Create(
                    "Deploy to Production",
                    "Deploy the application to production environment with proper monitoring, logging, and backup systems in place."
                )
            };

            // Add sample tasks to context
            await context.Tasks.AddRangeAsync(sampleTasks);
            await context.SaveChangesAsync();

            logger.LogInformation("Successfully seeded database with {TaskCount} sample tasks", sampleTasks.Length);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }
}