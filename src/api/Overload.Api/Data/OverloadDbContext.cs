using Microsoft.EntityFrameworkCore;
using Overload.Api.Domain;

namespace Overload.Api.Data;

/// <summary>
/// EF Core database context for Overload.
/// Entities (exercises, workouts, sets, ...) will be added as features are built.
/// </summary>
public class OverloadDbContext(DbContextOptions<OverloadDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<Exercise> Exercises => Set<Exercise>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OverloadDbContext).Assembly);
    }
}
