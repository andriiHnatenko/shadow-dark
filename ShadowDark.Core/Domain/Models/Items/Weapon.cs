namespace ShadowDark.Core.Domain.Models.Items;

public class Weapon : Item
{
    public WeaponType Type { get; set; } = new();

    public Range Range { get; set; } = new();

    public Dice[] Damage { get; set; } = [];

    public bool IsVersatile { get; set; } = false;

    public Dice[] VersatileDamage { get; set; } = [];

    public Guid[] PropertyIds { get; set; } = [];
}

public class WeaponType
{
    public bool Melee { get; set; } = false;

    public bool Ranged { get; set; } = false;

    public static WeaponType MeleeWeapon => new() { Melee = true };
    public static WeaponType RangeWeapon => new() { Ranged = true };
    public static WeaponType UniversalWeapon => new() { Melee = true, Ranged = true };
}