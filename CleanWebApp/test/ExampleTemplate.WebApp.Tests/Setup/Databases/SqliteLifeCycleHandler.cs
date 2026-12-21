using ExampleTemplate.Infrastructure.Database.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace ExampleTemplate.WebApp.Tests.Setup.Databases;

public sealed class SqliteLifeCycleHandler
    : IAsyncDisposable
{
    private readonly SqliteAppDbContext.ConnectionPersistor sqliteConnectionPersistor = new();

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        sqliteConnectionPersistor.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Sets up the in-memory sqlite database for user during tests.
    /// </summary>
    /// <returns>Cascading reference to self.</returns>
    public async Task<SqliteLifeCycleHandler> SetupAsync()
    {
        // Keep the named in-memory database alive for all application hosts and test contexts.
        await using var dbContext = new SqliteAppDbContext(new DbContextOptionsBuilder<SqliteAppDbContext>()
            .UseSqlite(SqliteAppDbContext.DEFAULT_CONNECTION_STRING)
            .Options, sqliteConnectionPersistor);

        // Create the ephemeral schema once before application hosts begin constructing pooled contexts.
        await dbContext.Database.EnsureCreatedAsync();

        return this;
    }
}