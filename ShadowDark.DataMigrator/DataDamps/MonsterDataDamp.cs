using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Creatures;
using ShadowDark.DataMigrator.DataDamps.Abstract;
using Range = ShadowDark.Core.Domain.Models.Range;
namespace ShadowDark.DataMigrator.DataDamps;

public class MonsterDataDamp : BaseDataDamp<Monster>
{
    public MonsterDataDamp() : base([Acolyte, Aboleth])
    {
    }

    public static readonly Monster Aboleth = new()
    {
        Id = Guid.NewGuid(),
        Name = "Aboleth",
        Description = "Enormous, antediluvian catfish covered in slime and tentacles. They hate all intelligent beings.",
        Alignment = Alignment.ChaoticNeutral,
        Level = 8,
        ArmorClass = 16,
        HitPoints = 39,
        Movement = [Range.NearRange],
        Stats = new StatBlock(
            str: 18,
            dex: 8,
            con: 16,
            intel: 18,
            wis: 14,
            cha: 14
        ),
        Actions =
        [
            "Tentacle Attack: +5 to hit, 1d8 damage + Curse",
            "Tail Attack: +5 to hit, 3d6 damage",
            "Curse: DC 15 CON or target gains a magical curse, turning into a deep one over 2d10 days.",
            "Enslave: In place of attacks, one creature within far must make DC 15 WIS or aboleth controls for 1d4 rounds.",
            "Telepathic: Reads the thoughts of all creatures within far."
        ]
    };

    public static readonly Monster Acolyte = new()
    {
        Id = Guid.NewGuid(),
        Name = "Acolyte",
        Description = "A religious trainee who knows basic rites and rituals.",
        Alignment = Alignment.LawfullGood,
        Level = 1,
        ArmorClass = 12,
        HitPoints = 4,
        Movement = [Range.NearRange],
        Stats = new StatBlock(
            str: 12,
            dex: 8,
            con: 10,
            intel: 8,
            wis: 14,
            cha: 10
        ),
        Actions =
        [
            "Mace: +1 to hit, 1d6 damage",
            "Spell: +2 to hit, WIS spell",
            "Healing Touch: DC 11 WIS Spell. Heal one creature within close for 1d4 HP"
        ]
    };
}
