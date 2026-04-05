namespace Vintora.MongoContext.Options;

public sealed class MongoDatabase
{
    public required string Name { get; init; }

    public bool IsDefault { get; init; }
}
