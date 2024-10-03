using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Creatures;
using ShadowDark.DataMigrator.DataDamps.Abstract;
using Range = ShadowDark.Core.Domain.Models.Range;

namespace ShadowDark.DataMigrator.DataDamps;

public class MountDataDump : BaseDataDamp<Mount>
{
    public MountDataDump() : base([Camel, SilverCamel, Horse, Donkey, WarHorse, Elephant, Scrag, WarScrag])
    {
    }

    public static readonly Mount Elephant = new()
    {
        Id = Guid.NewGuid(),
        Name = "Elephant",
        Description = "Mighty mammals with tough hide, flappy ears, and a trunk.",
        ArmorClass = 14,
        HitPoints = 34,
        Slots = 10,
        Cost = 400,
        CostType = Coin.Gold,
        Spooks = false,
        Rarity = MountRarity.Rare,
        Stats = new StatBlock(20, 10, 16, 6, 12, 6),
        Actions =
        [
            "2 tusks +6 (1d8)",
            "Charge: Move up to double near in a straight line and make 1 tusks attack. If hit, x3 damage."
        ],
        Alignment = Alignment.TrueNeutral,
        Level = 7,
        Movement = [Range.NearRange]
    };

    public static readonly Mount Camel = new()
    {
        Id = Guid.NewGuid(),
        Name = "Camel",
        Description = "Ornery, tan-furred desert beasts.",
        ArmorClass = 10,
        HitPoints = 12,
        Slots = 4,
        Cost = 50,
        CostType = Coin.Gold,
        Spooks = true,
        Rarity = MountRarity.Common,
        Stats = new StatBlock(12, 10, 14, 8, 10, 6),
        Actions = ["1 hoof +3 (1d6)"],
        Alignment = Alignment.TrueNeutral,
        Level = 2,
        Movement = [Range.NearRange] //TODO: Double near range
    };

    public static readonly Mount SilverCamel = new()
    {
        Id = Guid.NewGuid(),
        Name = "Camel, Silver",
        Description = "Rare camels with soft, silvery hair and affable dispositions.",
        ArmorClass = 10,
        HitPoints = 13,
        Slots = 4,
        Cost = 200,
        CostType = Coin.Gold,
        Spooks = false,
        Rarity = MountRarity.Rare,
        Stats = new StatBlock(12, 10, 14, 8, 10, 6),
        Actions =
        [
            "1 hoof +3 (1d6)",
            "1 spit (near) +0 (1d4)"
        ],
        Alignment = Alignment.TrueNeutral,
        Level = 2,
        Movement = [Range.NearRange] //TODO: Double near range
    };

    public static readonly Mount Donkey = new()
    {
        Id = Guid.NewGuid(),
        Name = "Donkey",
        Description = "Stocky, long-eared cousins of horses that are capable haulers.",
        ArmorClass = 10,
        HitPoints = 6,
        Slots = 3,
        Cost = 40,
        CostType = Coin.Gold,
        Spooks = true,
        Rarity = MountRarity.Common,
        Stats = new StatBlock(10, 8, 12, 6, 8, 4),
        Actions = ["1 hoof +3 (1d4)"],
        Alignment = Alignment.TrueNeutral,
        Level = 1,
        Movement = [Range.NearRange]
    };

    public static readonly Mount Horse = new()
    {
        Id = Guid.NewGuid(),
        Name = "Horse",
        Description = "Powerful, swift herd animals that roam open plains.",
        ArmorClass = 11,
        HitPoints = 11,
        Slots = 4,
        Cost = 50,
        CostType = Coin.Gold,
        Spooks = true,
        Rarity = MountRarity.Common,
        Stats = new StatBlock(12, 10, 14, 8, 10, 6),
        Actions = ["1 hoof +3 (1d6)"],
        Alignment = Alignment.TrueNeutral,
        Level = 2,
        Movement = [Range.NearRange] //TODO: Double near range
    };

    public static readonly Mount WarHorse = new()
    {
        Id = Guid.NewGuid(),
        Name = "War Horse",
        Description = "Muscular destriers trained to carry warriors into combat.",
        ArmorClass = 11,
        HitPoints = 15,
        Slots = 4,
        Cost = 100,
        CostType = Coin.Gold,
        Spooks = false,
        Rarity = MountRarity.Uncommon,
        Stats = new StatBlock(14, 12, 16, 8, 10, 6),
        Actions = ["1 hooves +4 (1d6)"],
        Alignment = Alignment.TrueNeutral,
        Level = 3,
        Movement = [Range.NearRange] //TODO: Double near range
    };

    public static readonly Mount Scrag = new()
    {
        Id = Guid.NewGuid(),
        Name = "Scrag",
        Description = "Tan monitor lizards as large as cows that scamper low to the ground on wall-clinging feet.",
        ArmorClass = 12,
        HitPoints = 11,
        Slots = 5,
        Cost = 150,
        CostType = Coin.Gold,
        Spooks = true,
        Rarity = MountRarity.Uncommon,
        Stats = new StatBlock(16, 10, 18, 6, 10, 4),
        Actions = ["1 claw +2 (1d6)"],
        Alignment = Alignment.TrueNeutral,
        Level = 2,
        Movement = [Range.NearRange]
    };

    public static readonly Mount WarScrag = new()
    {
        Id = Guid.NewGuid(),
        Name = "War Scrag",
        Description = "Oversized scrag lizards trained to be unflinching in combat.",
        ArmorClass = 12,
        HitPoints = 15,
        Slots = 5,
        Cost = 250,
        CostType = Coin.Gold,
        Spooks = false,
        Rarity = MountRarity.Rare,
        Stats = new StatBlock(16, 10, 18, 6, 10, 4),
        Actions = ["1 claw +3 (1d6)"],
        Alignment = Alignment.TrueNeutral,
        Level = 3,
        Movement = [Range.NearRange]
    };
}

