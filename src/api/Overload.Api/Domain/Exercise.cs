namespace Overload.Api.Domain;

public class Exercise
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required Guid? UserId { get; set; }
    public required Guid MuscleGroupId { get; set; }
    public MuscleGroup MuscleGroup { get; set; } = null!;
    public DateTimeOffset? ArchivedAt { get; set; }
}
