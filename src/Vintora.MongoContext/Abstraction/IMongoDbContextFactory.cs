using MongoDB.Driver;

namespace Vintora.MongoContext.Abstraction;

public interface IMongoDbContextFactory
{
    IMongoCollection<TDocument> GetCollection<TDocument>(
        string? connectionName = null,
        string? databaseName = null);
}
