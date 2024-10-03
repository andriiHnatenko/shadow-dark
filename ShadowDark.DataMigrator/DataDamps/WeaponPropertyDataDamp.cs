using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.DataMigrator.DataDamps.Abstract;

namespace ShadowDark.DataMigrator.DataDamps;

public class WeaponPropertyDataDamp : BaseDataDamp<WeaponProperty>
{
    public WeaponPropertyDataDamp() : base([Finesse, Loading, Thrown, TwoHanded, Lash, Blowgun, Bolas, Shuriken])
    {
    }

    public readonly static WeaponProperty Finesse = new ()
    {
        Id = Guid.NewGuid(),
        Name = "Finesse (F).",
        Description = "You can use your Strength or Dexterity when attacking with this weapon."
    };

    public readonly static WeaponProperty Loading = new()
    {
        Id = Guid.NewGuid(),
        Name = "Loading (L).",
        Description = "You must forgo moving to reload this weapon."
    };

    public readonly static WeaponProperty Thrown = new()
    {
        Id = Guid.NewGuid(),
        Name = "Thrown (Th).",
        Description = "You can throw this weapon to make a ranged attack with it using Strength."
    };

    public readonly static WeaponProperty TwoHanded = new()
    {
        Id = Guid.NewGuid(),
        Name = "Two-handed (2H).",
        Description = "You must use this weapon with two hands."
    };

    public readonly static WeaponProperty Lash = new()
    {
        Id = Guid.NewGuid(),
        Name = "Lash (La).",
        Description = "When you make a ranged attack with this weapon, it does not leave your grasp"
    };

    public readonly static WeaponProperty Blowgun = new()
    {
        Id = Guid.NewGuid(),
        Name = "Blowgun.",
        Description = "Firing this weapon from hiding doesn't reveal your position."
    };

    public readonly static WeaponProperty Bolas = new()
    {
        Id = Guid.NewGuid(),
        Name = "Bolas.",
        Description = "When you hit a legged creature the size of a horse or smaller, the target's speed is reduced to close until it frees itself (DC 15 STR or DEX check)."
    };

    public readonly static WeaponProperty Shuriken = new()
    {
        Id = Guid.NewGuid(),
        Name = "Shuriken.",
        Description = "Can be thrown into the ground. Living creatures who step on it take 1 damage and can only move at half speed for 10 rounds."
    };
}
