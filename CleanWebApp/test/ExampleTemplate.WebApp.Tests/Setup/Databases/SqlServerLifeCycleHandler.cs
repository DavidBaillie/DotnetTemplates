using ExampleTemplate.Infrastructure.Database.EntityFramework.SqlServer;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

namespace ExampleTemplate.WebApp.Tests.Setup.Databases;

internal sealed class SqlServerLifeCycleHandler
    : IAsyncDisposable
{
    private readonly MsSqlContainer sqlServerContainer =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await sqlServerContainer.DisposeAsync();
    }

    /// <summary>
    /// Sets up the SQL Server database container for integration tests.
    /// </summary>
    /// <returns>A reference to this lifecycle handler.</returns>
    public async Task<SqlServerLifeCycleHandler> SetupAsync()
    {
        await sqlServerContainer.StartAsync();

        var connectionString = sqlServerContainer.GetConnectionString();
        Environment.SetEnvironmentVariable("Database__ConnectionString", connectionString);

        var contextOptions = new DbContextOptionsBuilder<SqlServerAppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var dbContext = new SqlServerAppDbContext(contextOptions);
        await dbContext.Database.MigrateAsync();

        return this;
    }
}
