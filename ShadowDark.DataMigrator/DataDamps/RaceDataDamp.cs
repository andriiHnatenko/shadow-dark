using MongoDB.Driver;
using ShadowDark.Core.Domain.Models;

namespace ShadowDark.DataMigrator.DataDamps;

public static class RaceDataDamp
{
    public static async Task InsertDataAsync(
        IMongoDatabase database,
        CancellationToken cancellationToken)
    {
        var collectionName = typeof(Ancestry).Name;
        var collection = database.GetCollection<Ancestry>(collectionName);

        foreach (var race in races)
        {
            var exists = await collection.Find(x => x.Id == race.Id).FirstOrDefaultAsync();
            if (exists is null)
            {
                await collection.InsertOneAsync(race, new InsertOneOptions(), cancellationToken);
            }
        }
    }

    public static Guid HumanId = new Guid("43c8adfc-3bd2-46de-85c3-4594bdebab51");
    public static Guid DwarfId = new Guid("905ffae7-68ba-4309-9d63-b19f4f19930b");
    public static Guid ElfId = new Guid("ae88413f-437f-4186-8720-918b6420dadd");
    public static Guid GoblinId = new Guid("aadb83f0-67ba-456d-82e3-e9d4acb92c20");
    public static Guid HalfOrcId = new Guid("4d187663-15ab-4a54-91f7-f37e87f62e75");
    public static Guid KoboldId = new Guid("b7bb035d-d84c-4e42-b6fc-f5ed49329710");
    public static Guid HalflingId = new Guid("a7b92841-2c0e-4050-998a-6787faa2bfd0");

    private static Ancestry[] races =
    {
        new()
        {
            Id = HumanId,
            Name = "Human",
            Description = "Bold, adaptable, and diverse people who learn quickly and accomplish mighty deeds.",
            AdditionalLanguageCount = 1,
            LanguageIds = [LanguageDataDamp.CommonLanguageId],
            Properties = new Dictionary<string, string> { { "Ambitious", "You gain one additional talent roll at 1st level." } }
        },
        new()
        {
            Id = DwarfId,
            Name = "Dwarf",
            Description = "Brave, stalwart folk as sturdy as the stone kingdoms they carve inside mountains.",
            AdditionalLanguageCount = 0,
            LanguageIds = [LanguageDataDamp.CommonLanguageId, LanguageDataDamp.DwarvishLanguageId],
            Properties = new Dictionary<string, string> { { "Stout", "Start with +2 HP. Roll your hit point gains with advantage." } }
        },
        new()
        {
            Id = ElfId,
            Name = "Elf",
            Description = "Ethereal, graceful people who revere knowledge and beauty. Elves see far and live long.",
            AdditionalLanguageCount = 0,
            LanguageIds = [LanguageDataDamp.CommonLanguageId, LanguageDataDamp.ElvishLanguageId, LanguageDataDamp.SylvanLanguageId],
            Properties = new Dictionary<string, string> { { "Farsight", "You get a +1 bonus to attack rolls with ranged weapons or a +1 bonus to spellcasting checks." } }
        },
        new()
        {
            Id = GoblinId,
            Name = "Goblin",
            Description = "Green, clever beings who thrive in dark, cramped places. As fierce as they are tiny.",
            AdditionalLanguageCount = 0,
            LanguageIds = [LanguageDataDamp.CommonLanguageId, LanguageDataDamp.GoblinLanguageId],
            Properties = new Dictionary<string, string> { { "Keen senses", "You can't be surprised." } }
        },
        new()
        {
            Id = HalflingId,
            Name = "Halfling",
            Description = "Small, cheerful country folk with mischievous streaks. They enjoy life’s simple pleasures.",
            AdditionalLanguageCount = 0,
            LanguageIds = [LanguageDataDamp.CommonLanguageId],
            Properties = new Dictionary<string, string> { { "Stealthy", "Once per day, you can become invisible for 3 rounds." } }
        },
        new()
        {
            Id = HalfOrcId,
            Name = "Half-Orc",
            Description = "Towering, tusked warriors who are as daring as humans and as relentless as orcs.",
            AdditionalLanguageCount = 0,
            LanguageIds = [LanguageDataDamp.CommonLanguageId, LanguageDataDamp.OrcishLanguageId],
            Properties = new Dictionary<string, string> { { "Mighty", "You have a +1 bonus to attack and damage rolls with melee weapons." } }
        },
        new()
        {
            Id = KoboldId,
            Name = "Kobold",
            Description = "Tiny, humanoid dog-lizards with a penchant for tinkering, trap building, and a hint of magic.",
            AdditionalLanguageCount = 0,
            LanguageIds = [LanguageDataDamp.CommonLanguageId, LanguageDataDamp.DraconicLanguageId],
            Properties = new Dictionary<string, string> { { "Knack", "You get +1 to spellcasting checks or may begin each session with a luck token." } }
        }
    };
}
