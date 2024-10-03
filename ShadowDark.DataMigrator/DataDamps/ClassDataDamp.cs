using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Spells;
using ShadowDark.DataMigrator.DataDamps.Abstract;
using Weap = ShadowDark.DataMigrator.DataDamps.WeaponDataDamp;

namespace ShadowDark.DataMigrator.DataDamps;

public class ClassDataDamp : BaseDataDamp<Class>
{
    public ClassDataDamp() : base([Fighter, Priest, Thief])
    {
    }

    public readonly static Class Fighter = new()
    {
        Id = Guid.NewGuid(),
        Name = "Fighter",
        Description = "Blood-soaked gladiators in dented armor, acrobatic duelists with darting swords, or far-eyed elven archers who carve their legends with steel and grit",
        Weapons = [Weap.AllWeapon],
        Armor = [ArmorDataDamp.LeatherArmor, ArmorDataDamp.PlateMail, ArmorDataDamp.Chainmail, ArmorDataDamp.MithralChainmail, ArmorDataDamp.MithralPlateMail, ArmorDataDamp.Shield],
        HitPoints = [Dice.D8],
        Spellcasting = null,
        OptionalFeaturs = null,
        Languages = null, //TODO: reconsider how to make it
        Talents = new RandomTable<string>
        {
            Dices = [Dice.D6, Dice.D6],
            Results = [
                new ([2], "Gain Weapon Mastery with one additional weapon type"),
                new ([3, 4, 5, 6], "+1 to melee and ranged attacks"),
                new ([7, 8 , 9], "+2 to Strength, Dexterity, or Constitution stat"),
                new ([10, 11], "Choose one kind of armor. You get +1 AC from that armor"),
                new ([12], "Choose a talent or +2 points to distribute to stats")]
        },
        Properties = new Dictionary<string, string>
        {
            { "Hauler.", "Add your Constitution modifier, if positive, to your gear slots." },
            { "Weapon Mastery.", "Choose one type of weapon, such as longswords. You gain +1 to attack and damage with that weapon type. In addition, add half your level to these rolls (round down)." },
            { "Grit.", "Choose Strength or Dexterity. You have advantage on checks of that type to overcome an opposing force, such as kicking open a stuck door (Strength) or slipping free of rusty chains (Dexterity)." },
        }
    };

    public readonly static Class Priest = new()
    {
        Id = Guid.NewGuid(),
        Name = "Priest",
        Description = "Crusading templars, prophetic shamans, or mad-eyed zealots who wield the power of their gods to cleanse the unholy",
        Weapons = [Weap.Club, Weap.Crossbow, Weap.Dagger, Weap.Mace, Weap.Longsword, Weap.Staff, Weap.Warhammer],
        Armor = [ArmorDataDamp.LeatherArmor, ArmorDataDamp.PlateMail, ArmorDataDamp.Chainmail, ArmorDataDamp.MithralChainmail, ArmorDataDamp.MithralPlateMail, ArmorDataDamp.Shield],
        Languages = [LanguageDataDamp.Celestial, LanguageDataDamp.Primordial, LanguageDataDamp.Diabolic],
        HitPoints = [Dice.D6],
        OptionalFeaturs = null,
        Properties = new Dictionary<string, string>
        {
            {"Turn Undead.", "You know the turn undead spell. It doesn’t count toward your number of known spells." },
            {"Deity.", "Choose a god to serve who matches your alignment (see Deities, pg. 28). You have a holy symbol for your god (it takes up no gear slots)." },
            {"Spellcasting.", "You can cast priest spells you know. You know two tier 1 spells of your choice from the priest spell list on pg. 51. Each time you gain a level, you choose new priest spells to learn according to the Priest Spells Known table. For casting priest spells, see Spellcasting on pg. 44." },
        },
        Talents = new RandomTable<string>
        {
            Dices = [Dice.D6, Dice.D6],
            Results = [
                new ([2], "Gain advantage on casting one spell you know"),
                new ([3, 4, 5, 6], "+1 to melee or ranged attacks"),
                new ([7, 8 , 9], "+1 to priest spellcasting checks"),
                new ([10, 11], "+2 to Strength or Wisdom stat"),
                new ([12], "Choose a talent or +2 points to distribute to stats")]
        },
        Spellcasting = new ClassSpellcasting
        {
            SpellcastingStat = "Wis",
            SpellcastingType = SpellType.Priest,
            SpellsKnown = [
                [2, 0, 0, 0, 0],
                [3, 0, 0, 0, 0],
                [3, 1, 0, 0, 0],
                [3, 2, 0, 0, 0],
                [3, 2, 1, 0, 0],
                [3, 2, 2, 0, 0],
                [3, 3, 2, 1, 0],
                [3, 3, 2, 2, 0],
                [3, 3, 2, 2, 1],
                [3, 3, 3, 2, 2],
            ]
        }
    };

    public readonly static Class Thief = new()
    {
        Id = Guid.NewGuid(),
        Name = "Thief",
        Description = "Rooftop assassins, grinning con artists, or cloaked cat burglars who can pluck a gem from the \r\nclaws of a sleeping demon and sell it for twice its worth",
        Weapons = [Weap.Dagger, Weap.Crossbow, Weap.Club, Weap.Shortbow, Weap.Shortsword],
        Armor = [ArmorDataDamp.LeatherArmor, ArmorDataDamp.MithralChainmail],
        HitPoints = [Dice.D4],
        Properties = new Dictionary<string, string>
        {
            { "Backstab.", "If you hit a creature who is unaware of your attack, you deal an extra weapon die of damage. Add additional weapon dice of damage equal to half your level (round down)." },
            { "Thievery.", "You are adept at thieving skills and have the necessary tools of the trade secreted on your person (they take up no gear slots). You are trained in the following tasks and have advantage on \r\nany associated checks: • Climbing • Sneaking and hiding • Applying disguises • Finding and disabling traps • Delicate tasks such as picking pockets and opening locks" }
        },
        Talents = new RandomTable<string>
        {
            Dices = [Dice.D6, Dice.D6],
            Results = [
                new ([2], "Gain advantage on initiative rolls (reroll if duplicate)"),
                new ([3, 4, 5, 6], "Your Backstab deals +1 dice of damage"),
                new ([7, 8 , 9], "+2 to Strength, Dexterity, or Charisma stat"),
                new ([10, 11], "+1 to melee and ranged attacks"),
                new ([12], "Choose a talent or +2 points to distribute to stats")]
        },
        Languages = null,
        OptionalFeaturs = null,
        Spellcasting = null,
    };
}
