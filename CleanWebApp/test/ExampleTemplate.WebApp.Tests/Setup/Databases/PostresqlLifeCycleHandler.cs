using ExampleTemplate.Infrastructure.Database.EntityFramework.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace ExampleTemplate.WebApp.Tests.Setup.Databases;

internal sealed class PostresqlLifeCycleHandler
    : IAsyncDisposable
{
    private readonly PostgreSqlContainer psqlContainer = new PostgreSqlBuilder("postgres:18-alpine").Build();

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await psqlContainer.DisposeAsync();
    }

    /// <summary>
    /// Handles setting up the PostgreSQL database container inside a local docker 
    /// image for the test project to use. 
    /// </summary>
    /// <returns>Cascading reference to self.</returns>
    public async Task<PostresqlLifeCycleHandler> SetupAsync()
    {
        // Spin up a PostgreSQL database.
        await psqlContainer.StartAsync();

        var connectionString = psqlContainer.GetConnectionString();
        Environment.SetEnvironmentVariable("Database__ConnectionString", connectionString + "; Include Error Detail=true");

        var contextOptions = new DbContextOptionsBuilder<PostgresAppDbContext>()
                    .UseNpgsql(connectionString)
                    .Options;

        using var dbContext = new PostgresAppDbContext(contextOptions);
        await dbContext.Database.MigrateAsync();

        return this;
    }
}