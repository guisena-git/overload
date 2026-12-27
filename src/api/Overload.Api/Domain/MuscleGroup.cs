namespace Overload.Api.Domain;

public class MuscleGroup
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    /// <summary>Hex color, e.g. "#E74C3C".</summary>
    public required string Color { get; set; }
}
