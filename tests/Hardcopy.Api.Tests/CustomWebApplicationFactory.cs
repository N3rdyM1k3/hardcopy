using Hardcopy.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hardcopy.Api.Tests;

/// <summary>
/// Custom WebApplicationFactory for API integration tests.
/// Configures in-memory database and other test-specific services.
/// </summary>
public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    // Generate database name once per factory instance
    private readonly string _databaseName = "TestDatabase_" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove all EF Core and DbContext related registrations
            var descriptorsToRemove = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<HardcopyDbContext>) ||
                d.ServiceType == typeof(DbContextOptions) ||
                d.ServiceType == typeof(HardcopyDbContext) ||
                d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true ||
                d.ImplementationType?.FullName?.Contains("SqlServer") == true)
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
            {
                services.Remove(descriptor);
            }

            // Capture database name in local variable for lambda closure
            var dbName = _databaseName;

            // Add in-memory database for testing
            services.AddDbContext<HardcopyDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });
        });

        builder.UseEnvironment("Development");
    }
}
