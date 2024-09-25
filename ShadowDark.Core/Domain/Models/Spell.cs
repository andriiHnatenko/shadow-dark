namespace ShadowDark.Core.Domain.Models;

internal class Spell
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public SpellTier Tier { get; set; }

    // TODO: Reconsider. Can be 1 round, dice roll, instant or concentration.
    public string Duration { get; set; }

    public Range Range { get; set; } = new();

    public required string Description {  get; set; }
}

internal enum SpellTier
{
    First = 1,
    Second,
    Third,
    Forth,
    Fifth
}