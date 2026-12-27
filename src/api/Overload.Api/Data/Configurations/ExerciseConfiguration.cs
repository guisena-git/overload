using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Overload.Api.Domain;

namespace Overload.Api.Data.Configurations;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.ToTable("Exercise");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(e => e.UserId).IsRequired(false);
        builder.Property(e => e.MuscleGroupId).IsRequired();
        builder.Property(e => e.ArchivedAt)
            .IsRequired(false)
            .HasPrecision(0);
        builder.HasOne(e => e.MuscleGroup)
            .WithMany()
            .HasForeignKey(e => e.MuscleGroupId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => new { e.UserId, e.Name })
            .IsUnique()
            .HasFilter("[ArchivedAt] IS NULL");
    }
}
