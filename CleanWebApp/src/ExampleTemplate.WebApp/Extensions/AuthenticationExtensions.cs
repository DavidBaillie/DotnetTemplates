using ExampleTemplate.Domain.Constants;
using ExampleTemplate.Domain.Models.Options;
using ExampleTemplate.WebApp.Policies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace ExampleTemplate.WebApp.Extensions;

/// <summary>Provides authentication and authorization service registration.</summary>
public static class AuthenticationExtensions
{
    /// <summary>Registers JWT authentication and authorization services.</summary>
    /// <param name="services">The service collection to add authentication services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The supplied service collection.</returns>
    public static IServiceCollection RegisterAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var authOptions = configuration
            .GetSection("Authentication")
            .Get<AuthenticationSettings>() ?? new();

        services
            .AddOptions<AuthenticationSettings>()
            .BindConfiguration("Authentication")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
#if DEBUG
                options.RequireHttpsMetadata = false;
#endif

                options.MapInboundClaims = false;
                options.MetadataAddress = authOptions.WellKnownEndpoint;
                options.TokenValidationParameters = new()
                {
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidIssuer = authOptions.Issuer
                };
            });

        services.AddScoped<IAuthorizationHandler, AdminRequirementHandler>();

        services
            .AddAuthorizationBuilder()
            .AddPolicy(PolicyNameConstants.ADMIN_POLICY, policy =>
            {
                policy.AddRequirements(new AdminRequirement());
            });

        return services;
    }
}