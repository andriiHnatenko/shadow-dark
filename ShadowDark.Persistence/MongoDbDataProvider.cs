using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ShadowDark.Core;
using System.Linq.Expressions;

namespace ShadowDark.Persistence;

public class MongoDbDataProvider<TModel> : IDataProvider<TModel> where TModel : class
{
    protected readonly IMongoDatabase database;
    protected readonly IMongoCollection<TModel> collection;

    public MongoDbDataProvider(IOptions<MongoDbOptions> options)
    {
        var client = new MongoClient(options.Value.DefaultConnection);
        this.database = client.GetDatabase(options.Value.DatabaseName);
        var collectionName = typeof(TModel).Name;
        this.collection = database.GetCollection<TModel>(collectionName);
    }

    public virtual async Task<TModel> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TModel>.Filter.Eq("Id", id);

        return await collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<ICollection<TModel>> GetAsync(int skip, int take, Expression<Func<TModel, bool>>? condition = null, CancellationToken cancellationToken = default)
    {
        if (condition is null)
        {
            condition = _ => true;
        }

        var results = await collection
            .Find(condition)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);

        return results;
    }
}
