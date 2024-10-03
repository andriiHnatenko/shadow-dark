namespace ShadowDark.Core.Domain.Models.Spells;

public class Spell
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public SpellTier Tier { get; set; }

    public SpellType Type { get; set; }

    // TODO: Reconsider. Can be 1 round, dice roll, instant or concentration.
    public required string Duration { get; set; }

    public Range Range { get; set; } = new();

    public required string Description { get; set; }
}

public enum SpellType
{
    Wizard,
    Priest,
    Witch
}