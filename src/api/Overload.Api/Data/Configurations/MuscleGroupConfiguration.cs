using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Overload.Api.Domain;

namespace Overload.Api.Data.Configurations;

public class MuscleGroupConfiguration : IEntityTypeConfiguration<MuscleGroup>
{
    public void Configure(EntityTypeBuilder<MuscleGroup> builder)
    {
        builder.ToTable("MuscleGroup");
        builder.HasKey(mg => mg.Id);
        builder.Property(mg => mg.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(mg => mg.Color)
            .IsRequired()
            .HasMaxLength(7)
            .IsFixedLength()
            .IsUnicode(false);
    }
}
