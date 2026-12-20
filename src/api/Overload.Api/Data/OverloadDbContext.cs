using Microsoft.EntityFrameworkCore;

namespace Overload.Api.Data;

/// <summary>
/// EF Core database context for Overload.
/// Entities (exercises, workouts, sets, ...) will be added as features are built.
/// </summary>
public class OverloadDbContext(DbContextOptions<OverloadDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OverloadDbContext).Assembly);
    }
}
