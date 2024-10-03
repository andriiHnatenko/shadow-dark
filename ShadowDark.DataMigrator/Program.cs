using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Creatures;
using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.Core.Domain.Models.Spells;
using ShadowDark.DataMigrator.DataDamps;
using ShadowDark.Persistence;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
        config.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureServices(services =>
    {
        services
            .AddOptions<MongoDbOptions>()
            .BindConfiguration("MongoDb");

        services.AddTransient<MigrationWorker>();
    })
    .Build();

using (var scope = host.Services.CreateScope())
{
    var worker = scope.ServiceProvider.GetRequiredService<MigrationWorker>();

    var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (sender, eventArgs) =>
    {
        Console.WriteLine("Cancellation requested...");
        cts.Cancel();
        eventArgs.Cancel = true;
    };

    await worker.MigrateAsync(cts.Token);
}

public class MigrationWorker(IOptions<MongoDbOptions> mongoDbOptions)
{
    public async Task MigrateAsync(CancellationToken cancellationToken)
    {
        var client = new MongoClient(mongoDbOptions.Value.DefaultConnection);
        var database = client.GetDatabase(mongoDbOptions.Value.DatabaseName);
        
        await database.DropCollectionAsync(nameof(Language));
        await database.DropCollectionAsync(nameof(Ancestry));
        await database.DropCollectionAsync(nameof(WeaponProperty));
        await database.DropCollectionAsync(nameof(Weapon));
        await database.DropCollectionAsync(nameof(Armor));
        await database.DropCollectionAsync("Shield");
        await database.DropCollectionAsync(nameof(Item));
        await database.DropCollectionAsync(nameof(Class));
        await database.DropCollectionAsync(nameof(Mount));
        await database.DropCollectionAsync(nameof(Monster));
        await database.DropCollectionAsync(nameof(Title));
        await database.DropCollectionAsync(nameof(Spell));

        await new LanguageDataDamp().InsertDataAsync(database, cancellationToken);
        await new AncestryDataDamp().InsertDataAsync(database, cancellationToken);
        await new WeaponPropertyDataDamp().InsertDataAsync(database, cancellationToken);
        await new WeaponDataDamp().InsertDataAsync(database, cancellationToken);
        await new ArmorDataDamp().InsertDataAsync(database, cancellationToken);
        await new ItemDataDamp().InsertDataAsync(database, cancellationToken);
        await new ClassDataDamp().InsertDataAsync(database, cancellationToken);
        await new MountDataDump().InsertDataAsync(database, cancellationToken);
        await new MonsterDataDamp().InsertDataAsync(database, cancellationToken);
        await new TitleDataDamp().InsertDataAsync(database, cancellationToken);
        await new SpellsDataDamp().InsertDataAsync(database, cancellationToken);
    }
}
