using MongoDB.Driver;
using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Items;
using Range = ShadowDark.Core.Domain.Models.Range;
using Props = ShadowDark.DataMigrator.DataDamps.ItemPropertyDataDamp;

namespace ShadowDark.DataMigrator.DataDamps;

public static class WeaponDataDamp
{
    public static async Task InsertDataAsync(
        IMongoDatabase database,
        CancellationToken cancellationToken)
    {
        var collectionName = typeof(Weapon).Name;
        var collection = database.GetCollection<Weapon>(collectionName);

        foreach (var weapon in weapons)
        {
            var exists = await collection.Find(x => x.Id == weapon.Id).FirstOrDefaultAsync();
            if (exists is null)
            {
                await collection.InsertOneAsync(weapon, new InsertOneOptions(), cancellationToken);
            }
        }
    }

    public static Guid AllWeaponsId = new("07fe40d6-faee-4a6e-b06f-2510dc9c75b9");
    public static Guid BastardSwordID = new("b6e4a826-b165-4221-b425-ed9abefc6021");
    public static Guid ClubId = new("07854a06-c6da-436c-bdd9-82276a1bd91d");
    public static Guid CrossbowId = new("b95b5641-542f-4738-8b2f-4e937561f3f0");
    public static Guid DaggerId = new("9d480093-a91a-44c7-9a13-8e65f40f8b02");
    public static Guid GreataxeId = new("abe4e36b-540a-4a07-a36d-066738c0a917");
    public static Guid GreatswordId = new("865b8517-2234-4dab-9741-4fccd7f2a4e7");
    public static Guid JavelinId = new("4c9ab2da-1ba6-4d57-aaf5-94980721e52a");
    public static Guid LongbowId = new("772af25d-ed29-4051-b21e-26fd04b152d3");
    public static Guid LongswordId = new("84398467-add2-40d5-8364-39dde6959506");
    public static Guid MaceId = new("56ebfcac-45cc-46b7-a94a-092fa708273f");
    public static Guid ShortbowId = new("c269d739-be41-4ee3-a2ef-768aa74154b3");
    public static Guid ShortSwordId = new("b3a70352-4183-4553-a11b-d9bde8123795");
    public static Guid SpearId = new("54faec76-741f-47d8-aa8f-bdc212b2bc68");
    public static Guid StaffId = new("ef6d7291-6c3f-42a6-9ac4-4293272e1837");
    public static Guid WarhammerId = new("885d70a9-e4d2-4b55-8f0f-175979e638dd");
    public static Guid BlowgunId = new("caa2855c-4d9a-46c8-bf04-f95562af4cbe");
    public static Guid BolasId = new("2aaf8fae-8fc1-45eb-8880-76d3f9f39c89");
    public static Guid MorningstarId = new("b03b60e0-cee9-421f-aea9-3aeb46a12c41");
    public static Guid PikeId = new("cf951d04-f948-4e1c-ad45-115a0587638e");
    public static Guid RazorChainId = new("e5cd7ffb-40d9-49ae-b3f6-cf55b8ac1fed");
    public static Guid ScimitarId = new("0fa1f8a3-b52d-4dfb-a0f2-ea2b71856607");
    public static Guid ShurikenId = new("0abbfb38-6a18-4fd9-8938-90d981b2130e");
    public static Guid SlingId = new("cda36822-2545-4c84-8384-c6d409c7352f");
    public static Guid WhipId = new("5396a5f6-f86a-4e99-9cf8-4a1577fa6c51");

    private static readonly Weapon[] weapons = {
        new()
        {
            Id = AllWeaponsId,
            Name = "All Weapons",
            Damage = [],
        },
        new()
        {
            Id = BastardSwordID,
            Name = "Bastard sword",
            Damage = [Dice.D8],
            IsVersatile = true,
            VersatileDamage = [Dice.D10],
            Cost = 10,
            CostType = Coin.Gold,
            Slots = 2,
            QuantityPerSlot = -1,
            Range = Range.CloseRange,
            Type = WeaponType.MeleeWeapon
        },
        new()
        {
            Id = ClubId,
            Name = "Club",
            Damage = [Dice.D4],
            Cost = 5,
            CostType = Coin.Cooper,
            Slots = 1,
            QuantityPerSlot = 1,
            Range = Range.CloseRange,
            Type = WeaponType.MeleeWeapon
        },
        new()
        {
            Id = CrossbowId,
            Name = "Crossbow",
            Damage = [Dice.D6],
            Cost = 8,
            CostType = Coin.Gold,
            Slots = 1,
            QuantityPerSlot = 1,
            Range = Range.FarRange,
            Type = WeaponType.RangeWeapon,
            PropertyIds = [Props.LoadingId, Props.TwoHandedId]
        },
        new()
        {
            Id = DaggerId,
            Name = "Dagger",
            Damage = [Dice.D4],
            Cost = 1,
            CostType = Coin.Gold,
            Slots = 1,
            QuantityPerSlot = 1,
            Range = Range.CloseRange with { Near = true },
            Type = WeaponType.UniversalWeapon,
            PropertyIds = [Props.FinesseId, Props.ThrownId]
        }
    };
}
