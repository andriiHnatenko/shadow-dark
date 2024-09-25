namespace ShadowDark.Core.Domain.Models.Items;

internal class Weapon : Item
{
    public WeaponType Type { get; set; } = new();

    public Range Range { get; set; } = new();

    // TODO: Reconsider implementation.
    public object Dammage { get; set;}

    public ICollection<Property> Properties { get; set; } = Array.Empty<Property>();
}

internal class WeaponType
{
    public bool Melee { get; set; }

    public bool Ranged { get; set; }
}