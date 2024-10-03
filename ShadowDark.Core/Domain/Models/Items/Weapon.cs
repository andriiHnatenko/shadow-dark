namespace ShadowDark.Core.Domain.Models.Items;

public class Weapon : Item
{
    public WeaponType Type { get; set; } = new();

    public Range Range { get; set; } = new();

    public WeaponDamage Damage { get; set; } = new();

    public ICollection<WeaponProperty> Properties { get; set; } = [];
}

public class WeaponType
{
    public bool Melee { get; set; } = false;

    public bool Ranged { get; set; } = false;

    public static WeaponType MeleeWeapon => new() { Melee = true };
    public static WeaponType RangeWeapon => new() { Ranged = true };
    public static WeaponType UniversalWeapon => new() { Melee = true, Ranged = true };
}

public class WeaponProperty
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }
}

public class WeaponDamage
{

    public Dice[] Damage { get; set; } = [];

    public Dice[] VersatileDamage { get; set; } = [];

}