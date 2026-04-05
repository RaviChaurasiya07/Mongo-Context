using Vintora.MongoContext.Options;

namespace Vintora.MongoContext.Builders;

public sealed class MongoOptionBuilder
{
    private readonly List<MongoConnectionBuilder> _connections = [];

    public MongoOptionBuilder AddConnection(
        string name,
        string connectionString,
        Action<MongoConnectionBuilder>? configure = null)
    {
        var builder = new MongoConnectionBuilder(name, connectionString);
        configure?.Invoke(builder);
        _connections.Add(builder);
        return this;
    }

    internal MongoDbOptions Build()
    {
        return new MongoDbOptions
        {
            Connections = [.. _connections.Select(connection => connection.Build())]
        };
    }
}
