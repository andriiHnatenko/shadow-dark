using ShadowDark.Core.Domain.Models;
using ShadowDark.DataMigrator.DataDamps.Abstract;

namespace ShadowDark.DataMigrator.DataDamps;

public class LanguageDataDamp : BaseDataDamp<Language>
{
    public LanguageDataDamp() :
        base([Common, Elvish, Dwarvish, Goblin, Giant, Orcish, Reptilian, Sylvan, Thanian, Celestial, Draconic, Diabolic, Primordial])
    {
    }

    public readonly static Language Common = new()
    {
        Id = Guid.NewGuid(),
        Name = "Common",
        IsRare = false,
        Description = "Most humanoids"
    };

    public readonly static Language Elvish = new()
    {
        Id = Guid.NewGuid(),
        Name = "Elvish",
        IsRare = false,
        Description = "Elves"
    };

    public readonly static Language Dwarvish = new()
    {
        Id = Guid.NewGuid(),
        Name = "Dwarvish",
        IsRare = false,
        Description = "Dwarves"
    };

    public readonly static Language Goblin = new()
    {
        Id = Guid.NewGuid(),
        Name = "Goblin",
        IsRare = false,
        Description = "Bugbears, goblins, hobgoblins"
    };

    public readonly static Language Giant = new()
    {
        Id = Guid.NewGuid(),
        Name = "Giant",
        IsRare = true,
        Description = "Giants, ogres, trolls"
    };

    public readonly static Language Orcish = new()
    {
        Id = Guid.NewGuid(),
        Name = "Orcish",
        IsRare = false,
        Description = "Orcs"
    };

    public readonly static Language Reptilian = new()
    {
        Id = Guid.NewGuid(),
        Name = "Reptilian",
        IsRare = false,
        Description = "Lizardfolk, viperians"
    };

    public readonly static Language Sylvan = new()
    {
        Id = Guid.NewGuid(),
        Name = "Sylvan",
        IsRare = false,
        Description = "Centaurs, dryads, faeries"
    };

    public readonly static Language Thanian = new()
    {
        Id = Guid.NewGuid(),
        Name = "Thanian",
        IsRare = false,
        Description = "Minotaurs, beastmen, manticores"
    };

    //Rare languages
    public readonly static Language Celestial = new()
    {
        Id = Guid.NewGuid(),
        Name = "Celestial",
        IsRare = true,
        Description = "Angels"
    };

    public readonly static Language Draconic = new()
    {
        Id = Guid.NewGuid(),
        Name = "Draconic",
        IsRare = true,
        Description = "Dragons"
    };

    public readonly static Language Diabolic = new()
    {
        Id = Guid.NewGuid(),
        Name = "Diabolic",
        IsRare = true,
        Description = "Demons, devils"
    };

    public readonly static Language Primordial = new()
    {
        Id = Guid.NewGuid(),
        Name = "Primordial",
        IsRare = true,
        Description = "Elder things, elementals"
    };
}
