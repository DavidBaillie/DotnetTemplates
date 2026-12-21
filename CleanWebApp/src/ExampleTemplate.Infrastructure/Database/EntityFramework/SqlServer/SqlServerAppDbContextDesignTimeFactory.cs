using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExampleTemplate.Infrastructure.Database.EntityFramework.SqlServer;

/// <summary>
/// Provides a design-time factory for the SQL Server database provider.
/// </summary>
public sealed class SqlServerAppDbContextDesignTimeFactory
    : IDesignTimeDbContextFactory<SqlServerAppDbContext>
{
    SqlServerAppDbContext IDesignTimeDbContextFactory<SqlServerAppDbContext>.CreateDbContext(string[] args)
        => CreateDbContext();

    internal static SqlServerAppDbContext CreateDbContext()
        => new(new DbContextOptionsBuilder<SqlServerAppDbContext>()
            .UseSqlServer(Environment.GetEnvironmentVariable("Database__ConnectionString"))
            .Options
        );
}
