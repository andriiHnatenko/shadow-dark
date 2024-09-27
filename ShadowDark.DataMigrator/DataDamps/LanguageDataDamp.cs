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

    private static Language[] languages =
    {
        new()
        {
            Id = new Guid("62c25c03-2551-41b0-811e-11784ca72f3f"),
            Name = "Common",
            IsRare = false,
        },
        new()
        {
            Id = new Guid("c37e02f3-428c-444a-88f1-df542ba1ff6c"),
            Name = "Elvish",
            IsRare = false,
        }
    };
}
