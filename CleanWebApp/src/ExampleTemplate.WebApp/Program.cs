using ExampleTemplate.WebApp.Extensions;
using ExampleTemplate.Application.Extensions;
using ExampleTemplate.Infrastructure.Extensions;
using ExampleTemplate.WebApp.Middleware;
using ExampleTemplate.Domain.Models.Options;

namespace ExampleTemplate.WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // CONFIGURE DATABASE
        var databaseOptions = new DatabaseSettings();
        builder.Configuration.GetSection("Database").Bind(databaseOptions);

        builder.Services
            .AddOptions<DatabaseSettings>()
            .BindConfiguration("Database")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // CONFIGURE RATE LIMITING
        builder.Services.RegisterRateLimiting(builder.Configuration);

        // CONFIGURE CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("allow-all", x => x
                .AllowAnyHeader()
                .AllowAnyOrigin()
                .AllowAnyMethod());
        });

        // Add controllers instead of endpoints
        builder.Services.AddControllers(x => x.SuppressAsyncSuffixInActionNames = true);
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Example Template API",
                Version = "v1",
                Description = "A Controller-based Web API template with best practices for ASP.NET Core",
            });

            // Include XML comments if available
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

#if includeAuth
        builder.Services.RegisterAuthentication(builder.Configuration);
#endif

        builder.Services.AddApplicationServices();
        builder.Services.AddInfrastructureServices(databaseOptions);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors("allow-all");
        app.UseHttpsRedirection();
        app.UseRateLimiter();

#if includeAuth
        app.UseAuthentication();
        app.UseAuthorization();
#endif

        app.UseMiddleware<CorrelationMiddleware>();
#if requireApiKey
        app.UseMiddleware<ApiKeyMiddleware>();
#endif
        app.UseMiddleware<FallbackMiddleware>();
        app.MapHealthChecks();
        app.MapControllers();

        app.Run();
    }
}
