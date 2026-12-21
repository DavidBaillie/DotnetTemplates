using ExampleTemplate.Domain.Models.Options;
using System.Threading.RateLimiting;

namespace ExampleTemplate.WebApp.Extensions;

/// <summary>Provides rate-limiting service registration.</summary>
public static class RateLimitExtensions
{
    private const string GLOBAL_LIMIT_POLICY_KEY = "global";

    /// <summary>Registers rate-limiting options and policies.</summary>
    /// <param name="services">The service collection to add rate limiting to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The configured rate-limit settings.</returns>
    public static IServiceCollection RegisterRateLimiting(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var rateLimitOptions = configuration
            .GetSection("RateLimits")
            .Get<List<RateLimitSettings>>() ?? [];

        services
            .AddOptions<List<RateLimitSettings>>()
            .BindConfiguration("RateLimits")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddRateLimiter(options =>
        {
            // Define how rejections are handled
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                TimeSpan? retryAfter = null;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterValue))
                {
                    retryAfter = retryAfterValue;
                    context.HttpContext.Response.Headers.RetryAfter = retryAfterValue.TotalSeconds.ToString();
                }

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    error = "Too many requests",
                    message = "Rate limit exceeded. Please try again later.",
                    retryAfter = retryAfter?.TotalSeconds
                }, cancellationToken);
            };

            // Optional global limiter
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var globalLimits = rateLimitOptions.FirstOrDefault(x =>
                    x.PolicyName.Equals(GLOBAL_LIMIT_POLICY_KEY, StringComparison.InvariantCultureIgnoreCase));

                if (globalLimits is null || !globalLimits.Enabled)
                    return RateLimitPartition.GetNoLimiter(GLOBAL_LIMIT_POLICY_KEY);

                var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = globalLimits.PermitLimit,
                    Window = TimeSpan.FromSeconds(globalLimits.WindowSeconds),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = globalLimits.QueueLimit
                });
            });

            // For all other provided policies, register them.
            foreach (var policy in rateLimitOptions.Where(x =>
                !x.PolicyName.Equals(GLOBAL_LIMIT_POLICY_KEY, StringComparison.InvariantCultureIgnoreCase)))
            {
                options.AddPolicy(policy.PolicyName, context =>
                    {
                        if (!policy.Enabled)
                            return RateLimitPartition.GetNoLimiter(policy.PolicyName);

                        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                        return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = policy.PermitLimit,
                            Window = TimeSpan.FromSeconds(policy.WindowSeconds),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = policy.QueueLimit,
                        });
                    });
            }
        });

        return services;
    }
}