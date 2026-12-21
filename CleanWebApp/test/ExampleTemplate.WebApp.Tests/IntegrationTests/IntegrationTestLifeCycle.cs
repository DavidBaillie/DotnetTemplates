using ExampleTemplate.WebApp.Tests.Setup.Databases;

namespace ExampleTemplate.WebApp.Tests.IntegrationTests;

[SetUpFixture]
public sealed class IntegrationTestLifeCycle
{
    /// <summary>
    /// The default database provided (sqlite) when no selection is made
    /// </summary>
    private const string DEFAULT_DATABASE_PROVIDER = "sqlite";

#if (includePostgres)
    /// <summary>
    /// Key to use postgresql as the database provider
    /// </summary>
    private const string POSTGRESQL_DATABASE_PROVIDER = "postgresql";
#endif
#if (includeSqlServer)
    /// <summary>
    /// Key to use the SQL Server database provider
    /// </summary>
    private const string SQLSERVER_DATABASE_PROVIDER = "sqlserver";
#endif
    /// <summary>
    /// Collection of objects generated at <see cref="SetupAsync"/> which should be 
    /// disposed during the <see cref="TearDownAsync"/> process.
    /// </summary>
    private readonly List<IAsyncDisposable> lifetimeDisposables = [];

    /// <summary>
    /// Invoked once at the start for all tests found in this and child namespaces.
    /// </summary>
    [OneTimeSetUp]
    public async Task SetupAsync()
    {
        // Resolve which db provider the test would like to use.
        var databaseProvider = (Environment.GetEnvironmentVariable("Database__Provider")
            ?? Environment.GetEnvironmentVariable("DATABASE_PROVIDER")
            ?? DEFAULT_DATABASE_PROVIDER).ToLowerInvariant();


        if (databaseProvider.Equals(DEFAULT_DATABASE_PROVIDER, StringComparison.InvariantCultureIgnoreCase))
        {
            lifetimeDisposables.Add(await new SqliteLifeCycleHandler().SetupAsync());
        }
#if (includePostgres)
        else if (databaseProvider.Equals(POSTGRESQL_DATABASE_PROVIDER, StringComparison.InvariantCultureIgnoreCase))
        {
            lifetimeDisposables.Add(await new PostresqlLifeCycleHandler().SetupAsync());
        }
#endif
#if (includeSqlServer)
        else if (databaseProvider.Equals(SQLSERVER_DATABASE_PROVIDER, StringComparison.InvariantCultureIgnoreCase))
        {
            lifetimeDisposables.Add(await new SqlServerLifeCycleHandler().SetupAsync());
        }
#endif
        else
        {
            throw new ApplicationException($"No database provider found for {databaseProvider}");
        }

        TestContext.Progress.WriteLine($"Running Integration Tests\n");
    }

    [OneTimeTearDown]
    public async Task TearDownAsync()
    {
        foreach (var disposable in lifetimeDisposables)
        {
            await disposable.DisposeAsync();
        }

        TestContext.Progress.WriteLine($"Integration Tests Completed, cleaning up resources");
    }
}
