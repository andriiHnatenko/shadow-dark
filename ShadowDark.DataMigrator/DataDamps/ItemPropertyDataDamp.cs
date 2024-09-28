using MongoDB.Driver;
using ShadowDark.Core.Domain.Models.Items;

namespace ShadowDark.DataMigrator.DataDamps;

public static class ItemPropertyDataDamp
{
    public static async Task InsertDataAsync(
        IMongoDatabase database,
        CancellationToken cancellationToken)
    {
        var collectionName = typeof(Property).Name;
        var collection = database.GetCollection<Property>(collectionName);

        foreach (var property in properties)
        {
            var exists = await collection.Find(x => x.Id == property.Id).FirstOrDefaultAsync();
            if (exists is null)
            {
                await collection.InsertOneAsync(property, new InsertOneOptions(), cancellationToken);
            }
        }
    }

    public static readonly Guid FinesseId = new("7bdee346-2faa-4914-a3bc-fccb468010a2");
    public static readonly Guid LoadingId = new("097dac43-1ada-4815-a34d-3538be840e64");
    public static readonly Guid ThrownId = new("720e8d63-3ccf-4e87-b981-8d34e8ab9eaf");
    public static readonly Guid TwoHandedId = new ("5f205aeb-0e75-4f37-8a41-7d84f4fee340");
    public static readonly Guid LashId = new("2d579629-5966-45b2-9e9d-1fbdc5bda1ab");
    public static readonly Guid BlowgunId = new("b4fc8f8c-ad98-42c0-a742-60743b20c7f6");
    public static readonly Guid BolasId = new("6f8c430c-61f9-4939-9608-279c75e22fae");
    public static readonly Guid ShurikenId = new("894621e1-1499-4903-915e-908560b42055");

    private static readonly Property[] properties =
    {
        new()
        {
            Id = FinesseId,
            Name = "Finesse (F).",
            Description = "You can use your Strength or Dexterity when attacking with this weapon."
        },
        new()
        {
            Id = LoadingId,
            Name = "Loading (L).",
            Description = "You must forgo moving to reload this weapon."
        },
        new()
        {
            Id = ThrownId,
            Name = "Thrown (Th).",
            Description = "You can throw this weapon to make a ranged attack with it using Strength."
        },
        new()
        {
            Id = TwoHandedId,
            Name = "Two-handed (2H).",
            Description = "You must use this weapon with two hands."
        },
        new()
        {
            Id = LashId,
            Name = "Lash (La).",
            Description = "When you make a ranged attack with this weapon, it does not leave your grasp"
        },
        new()
        {
            Id = BlowgunId,
            Name = "Blowgun.",
            Description = "Firing this weapon from hiding doesn't reveal your position."
        },
        new()
        {
            Id = BolasId,
            Name = "Bolas.",
            Description = "When you hit a legged creature the size of a horse or smaller, the target's speed is reduced to close until it frees itself (DC 15 STR or DEX check)."
        },
        new()
        {
            Id = ShurikenId,
            Name = "Shuriken.",
            Description = "Can be thrown into the ground. Living creatures who step on it take 1 damage and can only move at half speed for 10 rounds."
        }
    };
}
