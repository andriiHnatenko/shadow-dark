namespace ShadowDark.Core.Domain.Models;

public class Title
{
    public required Guid Id { get; set; }

    public required int[] Levels { get; set; }

    public required string Name { get; set; }

    public required string ClassName { get; set; }

    public required AlignmentLaw AlignmentLaw { get; set; }
}
