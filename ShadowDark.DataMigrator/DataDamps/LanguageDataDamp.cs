using MongoDB.Driver;
using ShadowDark.Core.Domain.Models;

namespace ShadowDark.DataMigrator.DataDamps;

public static class LanguageDataDamp
{
    public static async Task InsertDataAsync(
        IMongoDatabase database,
        CancellationToken cancellationToken)
    {
        var collectionName = typeof(Language).Name;
        var collection = database.GetCollection<Language>(collectionName);

        foreach (var language in languages)
        {
            var exists = await collection.Find(x => x.Id == language.Id).FirstOrDefaultAsync();
            if (exists is null)
            {
                await collection.InsertOneAsync(language, new InsertOneOptions(), cancellationToken);
            }
        }
    }

    public static Guid CommonLanguageId = new("62c25c03-2551-41b0-811e-11784ca72f3f");
    public static Guid ElvishLanguageId = new("c37e02f3-428c-444a-88f1-df542ba1ff6c");
    public static Guid DwarvishLanguageId = new("401c9aee-694e-4096-840e-dbbd476da5fc");
    public static Guid GoblinLanguageId = new("1e1f0bef-efcd-4673-a034-7768750f7cfd");
    public static Guid DraconicLanguageId = new("3fca8dbc-6a64-48a1-859c-54a1b70d82c4");
    public static Guid OrcishLanguageId = new("cdb02f2a-91a1-451a-b83e-0929cbe0dbd6");
    public static Guid SylvanLanguageId = new("cb391ce4-2d32-48e2-b838-441061f0383e");

    private static Language[] languages =
    {
        new()
        {
            Id = CommonLanguageId,
            Name = "Common",
            IsRare = false,
        },
        new()
        {
            Id = ElvishLanguageId,
            Name = "Elvish",
            IsRare = false,
        },
        new()
        {
            Id = DwarvishLanguageId,
            Name = "Dwarvish",
            IsRare = false,
        },
        new()
        {
            Id = GoblinLanguageId,
            Name = "Goblin",
            IsRare = false,
        },
        new()
        {
            Id = DraconicLanguageId,
            Name = "Draconic",
            IsRare = true,
        },
        new()
        {
            Id = OrcishLanguageId,
            Name = "Orcish",
            IsRare = false,
        },
        new()
        {
            Id = SylvanLanguageId,
            Name = "Sylvan",
            IsRare = false,
        }
    };
}
