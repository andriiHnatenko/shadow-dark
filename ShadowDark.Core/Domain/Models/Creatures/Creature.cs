namespace ShadowDark.Core.Domain.Models.Creatures;

public class Creature
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public required Alignment Alignment { get; set; }

    public int Level { get; set; }

    public int ArmorClass {  get; set; }

    public int HitPoints { get; set; }

    public Range[] Movement { get; set; } = [Range.NearRange];

    public StatBlock Stats { get; set; } = new();

    public ICollection<string> Actions { get; set; } = [];
}
