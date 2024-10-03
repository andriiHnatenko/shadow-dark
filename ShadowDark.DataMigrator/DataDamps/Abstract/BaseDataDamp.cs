using MongoDB.Driver;

namespace ShadowDark.DataMigrator.DataDamps.Abstract;

public class BaseDataDamp<TModel>
{
    private readonly TModel[] dataItems;
    
    public BaseDataDamp(TModel[] dataItems)
    {
        this.dataItems = dataItems;
    }

    public async Task InsertDataAsync(
        IMongoDatabase database,
        CancellationToken cancellationToken)
    {
        var collectionName = typeof(TModel).Name;
        var collection = database.GetCollection<TModel>(collectionName);

        foreach (var dataItem in dataItems)
        {
            await collection.InsertOneAsync(dataItem, new InsertOneOptions(), cancellationToken);
        }
    }
}
