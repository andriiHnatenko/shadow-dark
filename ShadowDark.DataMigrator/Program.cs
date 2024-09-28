using Microsoft.Extensions.Options;
using MongoDB.Driver;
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

        await LanguageDataDamp.InsertDataAsync(database, cancellationToken);
        await RaceDataDamp.InsertDataAsync(database, cancellationToken);
        await ItemPropertyDataDamp.InsertDataAsync(database, cancellationToken);
        await WeaponDataDamp.InsertDataAsync(database, cancellationToken);
    }
}
