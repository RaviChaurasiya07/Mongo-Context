namespace Vintora.MongoContext.Abstraction;

public interface IRepositoryFactory
{
    IRepository<TDocument> Create<TDocument>(
        string? connectionName = null,
        string? databaseName = null);
}
