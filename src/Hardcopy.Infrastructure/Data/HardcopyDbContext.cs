using Hardcopy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hardcopy.Infrastructure.Data;

/// <summary>
/// Entity Framework Core database context for Hardcopy application.
/// </summary>
public class HardcopyDbContext : DbContext
{
    public HardcopyDbContext(DbContextOptions<HardcopyDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HardcopyDbContext).Assembly);
    }
}
