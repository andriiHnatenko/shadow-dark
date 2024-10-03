using MongoDB.Driver;
using ShadowDark.Core.Domain.Models;
using ShadowDark.DataMigrator.DataDamps.Abstract;

namespace ShadowDark.DataMigrator.DataDamps;

public class AncestryDataDamp : BaseDataDamp<Ancestry>
{
    public AncestryDataDamp() : base([Human, Dwarf, Elf, Goblin, Halfling, HalfOrc, Kobold])
    {
    }

    public readonly static Ancestry Human = new()
    {
        Id = Guid.NewGuid(),
        Name = "Human",
        Description = "Bold, adaptable, and diverse people who learn quickly and accomplish mighty deeds.",
        AdditionalLanguageCount = 1,
        Languages = [LanguageDataDamp.Common],
        Properties = new Dictionary<string, string> { { "Ambitious", "You gain one additional talent roll at 1st level." } }
    };

    public readonly static Ancestry Dwarf = new()
    {
        Id = Guid.NewGuid(),
        Name = "Dwarf",
        Description = "Brave, stalwart folk as sturdy as the stone kingdoms they carve inside mountains.",
        AdditionalLanguageCount = 0,
        Languages = [LanguageDataDamp.Common, LanguageDataDamp.Dwarvish],
        Properties = new Dictionary<string, string> { { "Stout", "Start with +2 HP. Roll your hit point gains with advantage." } }
    };

    public readonly static Ancestry Elf = new()
    {
        Id = Guid.NewGuid(),
        Name = "Elf",
        Description = "Ethereal, graceful people who revere knowledge and beauty. Elves see far and live long.",
        AdditionalLanguageCount = 0,
        Languages = [LanguageDataDamp.Common, LanguageDataDamp.Elvish, LanguageDataDamp.Sylvan],
        Properties = new Dictionary<string, string> { { "Farsight", "You get a +1 bonus to attack rolls with ranged weapons or a +1 bonus to spellcasting checks." } }

    };

    public readonly static Ancestry Goblin = new()
    {
        Id = Guid.NewGuid(),
        Name = "Goblin",
        Description = "Green, clever beings who thrive in dark, cramped places. As fierce as they are tiny.",
        AdditionalLanguageCount = 0,
        Languages = [LanguageDataDamp.Common, LanguageDataDamp.Goblin],
        Properties = new Dictionary<string, string> { { "Keen senses", "You can't be surprised." } }
    };

    public readonly static Ancestry Halfling = new()
    {
        Id = Guid.NewGuid(),
        Name = "Halfling",
        Description = "Small, cheerful country folk with mischievous streaks. They enjoy life’s simple pleasures.",
        AdditionalLanguageCount = 0,
        Languages = [LanguageDataDamp.Common],
        Properties = new Dictionary<string, string> { { "Stealthy", "Once per day, you can become invisible for 3 rounds." } }
    };

    public readonly static Ancestry HalfOrc = new()
    {
        Id = Guid.NewGuid(),
        Name = "Half-Orc",
        Description = "Towering, tusked warriors who are as daring as humans and as relentless as orcs.",
        AdditionalLanguageCount = 0,
        Languages = [LanguageDataDamp.Common, LanguageDataDamp.Orcish],
        Properties = new Dictionary<string, string> { { "Mighty", "You have a +1 bonus to attack and damage rolls with melee weapons." } }
    };

    public readonly static Ancestry Kobold = new()
    {
        Id = Guid.NewGuid(),
        Name = "Kobold",
        Description = "Tiny, humanoid dog-lizards with a penchant for tinkering, trap building, and a hint of magic.",
        AdditionalLanguageCount = 0,
        Languages = [LanguageDataDamp.Common, LanguageDataDamp.Draconic],
        Properties = new Dictionary<string, string> { { "Knack", "You get +1 to spellcasting checks or may begin each session with a luck token." } }
    };
}
