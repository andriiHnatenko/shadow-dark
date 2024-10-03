namespace ShadowDark.Core.Domain.Models.Creatures;

public class Mount : Creature
{
    public int Slots { get; set; }

    public int Cost { get; set; }

    public Coin CostType { get; set; }

    public bool Spooks { get; set; }

    public MountRarity Rarity { get; set; } = MountRarity.Common;
}

public enum MountRarity
{
    Common,
    Uncommon,
    Rare
}
