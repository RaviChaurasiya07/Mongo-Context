using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Vintora.MongoContext.Abstraction;
using Vintora.MongoContext.Helpers;
using Vintora.MongoContext.Options;

namespace Vintora.MongoContext.Context;

public sealed class MongoDbContextFactory : IMongoDbContextFactory
{
    private readonly MongoDbOptions _options;
    private readonly Dictionary<string, MongoClient> _clients = new(StringComparer.OrdinalIgnoreCase);

    public MongoDbContextFactory(IOptions<MongoDbOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
    }

    public IMongoCollection<TDocument> GetCollection<TDocument>(
        string? connectionName = null,
        string? databaseName = null)
    {
        var connection = ResolveConnection(connectionName);
        var database = ResolveDatabase(connection, databaseName);
        var client = GetOrCreateClient(connection);

        return client
            .GetDatabase(database.Name)
            .GetCollection<TDocument>(CollectionNameResolver.Resolve<TDocument>());
    }

    private MongoConnection ResolveConnection(string? connectionName)
    {
        if (_options.Connections.Count == 0)
        {
            throw new InvalidOperationException("No MongoDB connections have been configured.");
        }

        if (!string.IsNullOrWhiteSpace(connectionName))
        {
            return _options.Connections.FirstOrDefault(connection =>
                       string.Equals(connection.Name, connectionName, StringComparison.OrdinalIgnoreCase))
                   ?? throw new InvalidOperationException($"MongoDB connection '{connectionName}' was not found.");
        }

        return _options.Connections.FirstOrDefault(connection => connection.IsDefault)
               ?? _options.Connections[0];
    }

    private static MongoDatabase ResolveDatabase(MongoConnection connection, string? databaseName)
    {
        if (connection.Databases.Count == 0)
        {
            throw new InvalidOperationException(
                $"MongoDB connection '{connection.Name}' does not define any databases.");
        }

        if (!string.IsNullOrWhiteSpace(databaseName))
        {
            return connection.Databases.FirstOrDefault(database =>
                       string.Equals(database.Name, databaseName, StringComparison.OrdinalIgnoreCase))
                   ?? throw new InvalidOperationException(
                       $"MongoDB database '{databaseName}' was not found for connection '{connection.Name}'.");
        }

        return connection.Databases.FirstOrDefault(database => database.IsDefault)
               ?? connection.Databases[0];
    }

    private MongoClient GetOrCreateClient(MongoConnection connection)
    {
        if (_clients.TryGetValue(connection.Name, out var client))
        {
            return client;
        }

        client = new MongoClient(connection.ConnectionString);
        _clients[connection.Name] = client;
        return client;
    }
}
