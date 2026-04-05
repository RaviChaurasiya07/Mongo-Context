namespace Vintora.MongoContext.Options;

public sealed class MongoConnection
{
    public required string Name { get; init; }

    public required string ConnectionString { get; init; }

    public bool IsDefault { get; init; }

    public IReadOnlyList<MongoDatabase> Databases { get; init; } = [];
}
