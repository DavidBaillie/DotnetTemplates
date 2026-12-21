using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace ExampleTemplate.WebApp.Extensions;

public static class HealthCheckExtensions
{
    public static WebApplication MapHealthChecks(this WebApplication app)
    {
        // Map health check endpoints
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = _ => true,
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var result = JsonSerializer.Serialize(new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        description = e.Value.Description,
                        duration = e.Value.Duration.TotalMilliseconds
                    }),
                    totalDuration = report.TotalDuration.TotalMilliseconds
                });
                await context.Response.WriteAsync(result);
            }
        });

        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false // No checks, just returns 200 if app is running
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => true // All checks
        });

        return app;
    }
}