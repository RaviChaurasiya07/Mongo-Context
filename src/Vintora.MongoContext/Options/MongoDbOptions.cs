namespace Vintora.MongoContext.Options;

public sealed class MongoDbOptions
{
    public IReadOnlyList<MongoConnection> Connections { get; init; } = [];
}
