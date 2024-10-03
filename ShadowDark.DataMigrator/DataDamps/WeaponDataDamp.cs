using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.DataMigrator.DataDamps.Abstract;
using Props = ShadowDark.DataMigrator.DataDamps.WeaponPropertyDataDamp;
using Range = ShadowDark.Core.Domain.Models.Range;

namespace ShadowDark.DataMigrator.DataDamps;

public class WeaponDataDamp : BaseDataDamp<Weapon>
{

    public WeaponDataDamp() : base([
            AllWeapon,
            BastardSword, Club, Dagger, Greataxe, Greatsword, Longsword,
            Mace, Shortsword, Staff, Warhammer, Morningstar, Pike,
            Crossbow, Longbow, Shortbow, Blowgun, RazorChain, Scimitar,
            Sling, Javelin, Spear, Bolas, Shuriken, Whip])
    {
    }

    public static readonly Weapon AllWeapon = new()
    {
        Id = Guid.NewGuid(),
        Name = "All Weapons",
    };

    public static readonly Weapon BastardSword = new()
    {
        Id = Guid.NewGuid(),
        Name = "Bastard sword",
        Damage = new WeaponDamage { Damage = [Dice.D8], VersatileDamage = [Dice.D10] },
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 2,
        QuantityPerSlot = -1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon
    };

    public static readonly Weapon Club = new()
    {
        Id = Guid.NewGuid(),
        Name = "Club",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 5,
        CostType = Coin.Copper,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon
    };

    public static readonly Weapon Crossbow = new()
    {
        Id = Guid.NewGuid(),
        Name = "Crossbow",
        Damage = new WeaponDamage { Damage = [Dice.D6] },
        Cost = 8,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.FarRange,
        Type = WeaponType.RangeWeapon,
        Properties = [Props.Loading, Props.TwoHanded]
    };

    public static readonly Weapon Dagger = new()
    {
        Id = Guid.NewGuid(),
        Name = "Dagger",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 1,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange with { Near = true },
        Type = WeaponType.UniversalWeapon,
        Properties = [Props.Finesse, Props.Thrown]
    };

    public static readonly Weapon Greataxe = new()
    {
        Id = Guid.NewGuid(),
        Name = "Greataxe",
        Damage = new WeaponDamage { Damage = [Dice.D8], VersatileDamage = [Dice.D10] },
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 2,
        QuantityPerSlot = -1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon,
    };

    public static readonly Weapon Greatsword = new()
    {
        Id = Guid.NewGuid(),
        Name = "Greataxe",
        Damage = new WeaponDamage { Damage = [Dice.D12] },
        Cost = 12,
        CostType = Coin.Gold,
        Slots = 2,
        QuantityPerSlot = -1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon,
        Properties = [Props.TwoHanded]
    };

    public static readonly Weapon Javelin = new()
    {
        Id = Guid.NewGuid(),
        Name = "Javelin",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 5,
        CostType = Coin.Silver,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange with { Far = true },
        Type = WeaponType.UniversalWeapon,
        Properties = [Props.Thrown]
    };

    public static readonly Weapon Longbow = new()
    {
        Id = Guid.NewGuid(),
        Name = "Longbow",
        Damage = new WeaponDamage { Damage = [Dice.D8] },
        Cost = 8,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.FarRange,
        Type = WeaponType.RangeWeapon,
        Properties = [Props.TwoHanded]
    };

    public static readonly Weapon Longsword = new()
    {
        Id = Guid.NewGuid(),
        Name = "Longsword",
        Damage = new WeaponDamage { Damage = [Dice.D8] },
        Cost = 9,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon
    };

    public static readonly Weapon Mace = new()
    {
        Id = Guid.NewGuid(),
        Name = "Mace",
        Damage = new WeaponDamage { Damage = [Dice.D6] },
        Cost = 5,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon
    };

    public static readonly Weapon Shortbow = new()
    {
        Id = Guid.NewGuid(),
        Name = "Shortbow",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 6,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.FarRange,
        Type = WeaponType.RangeWeapon,
        Properties = [Props.TwoHanded]
    };

    public static readonly Weapon Shortsword = new()
    {
        Id = Guid.NewGuid(),
        Name = "Shortsword",
        Damage = new WeaponDamage { Damage = [Dice.D6] },
        Cost = 7,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon
    };

    public static readonly Weapon Spear = new()
    {
        Id = Guid.NewGuid(),
        Name = "Spear",
        Damage = new WeaponDamage { Damage = [Dice.D6] },
        Cost = 5,
        CostType = Coin.Silver,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange with { Near = true },
        Type = WeaponType.UniversalWeapon,
        Properties = [Props.Thrown]
    };

    public static readonly Weapon Staff = new()
    {
        Id = Guid.NewGuid(),
        Name = "Staff",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 5,
        CostType = Coin.Silver,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon,
        Properties = [Props.TwoHanded]
    };

    public static readonly Weapon Warhammer = new()
    {
        Id = Guid.NewGuid(),
        Name = "Warhammer",
        Damage = new WeaponDamage { Damage = [Dice.D10] },
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon,
        Properties = [Props.TwoHanded]
    };

    public static readonly Weapon Blowgun = new()
    {
        Id = Guid.NewGuid(),
        Name = "Blowgun",
        Damage = new WeaponDamage { Damage = [Dice.D1] },
        Cost = 5,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.NearRange,
        Type = WeaponType.RangeWeapon,
        Properties = [Props.Blowgun]
    };

    public static readonly Weapon Bolas = new()
    {
        Id = Guid.NewGuid(),
        Name = "Bolas",
        Damage = new WeaponDamage { Damage = [Dice.None] },
        Cost = 2,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.NearRange,
        Type = WeaponType.RangeWeapon,
        Properties = [Props.Bolas]
    };

    public static readonly Weapon Morningstar = new()
    {
        Id = Guid.NewGuid(),
        Name = "Morningstar",
        Damage = new WeaponDamage { Damage = [Dice.D6], VersatileDamage = [Dice.D8] },
        Cost = 5,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon,
    };

    public static readonly Weapon Pike = new()
    {
        Id = Guid.NewGuid(),
        Name = "Pike",
        Damage = new WeaponDamage { Damage = [Dice.D10] },
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 2,
        QuantityPerSlot = -1,
        Range = Range.CloseRange, //TODO: 2xClose range
        Type = WeaponType.MeleeWeapon,
        Properties= [Props.TwoHanded]
    };

    public static readonly Weapon RazorChain = new ()
    {
        Id = Guid.NewGuid(),
        Name = "Razor chain",
        Damage = new WeaponDamage { Damage = [Dice.D6] },
        Cost = 12,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange with { Near = true },
        Type = WeaponType.UniversalWeapon,
        Properties = [Props.Lash, Props.Finesse]
    };

    public static readonly Weapon Shuriken = new()
    {
        Id = Guid.NewGuid(),
        Name = "Shuriken",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 1,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.NearRange,
        Type = WeaponType.RangeWeapon,
        Properties = [Props.Shuriken]
    };

    public static readonly Weapon Scimitar = new()
    {
        Id = Guid.NewGuid(),
        Name = "Scimitar",
        Damage = new WeaponDamage { Damage = [Dice.D6] },
        Cost = 8,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange,
        Type = WeaponType.MeleeWeapon,
        Properties = [Props.Finesse]
    };

    public static readonly Weapon Sling = new()
    {
        Id = Guid.NewGuid(),
        Name = "Sling",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 5,
        CostType = Coin.Silver,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.FarRange,
        Type = WeaponType.RangeWeapon,
    };

    public static readonly Weapon Whip = new()
    {
        Id = Guid.NewGuid(),
        Name = "Whip",
        Damage = new WeaponDamage { Damage = [Dice.D4] },
        Cost = 10,
        CostType = Coin.Gold,
        Slots = 1,
        QuantityPerSlot = 1,
        Range = Range.CloseRange with { Near = true},
        Type = WeaponType.UniversalWeapon,
        Properties = [Props.Finesse, Props.Lash]
    };
}
