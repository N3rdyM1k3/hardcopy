using Hardcopy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hardcopy.Infrastructure.Tests;

/// <summary>
/// Factory for creating in-memory database contexts for testing.
/// </summary>
public static class TestDbContextFactory
{
    public static HardcopyDbContext Create(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<HardcopyDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        var context = new HardcopyDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    public static HardcopyDbContext CreateWithData(Action<HardcopyDbContext> seedAction, string? databaseName = null)
    {
        var context = Create(databaseName);
        seedAction(context);
        context.SaveChanges();
        return context;
    }
}
