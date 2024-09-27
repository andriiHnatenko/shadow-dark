namespace ShadowDark.Persistence;

public class MongoDbOptions
{
    public required string DefaultConnection { get; init; }

    public required string DatabaseName { get; init; }
}
