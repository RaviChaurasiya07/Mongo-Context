using Vintora.MongoContext.Abstraction;

namespace Vintora.MongoContext.Repositories;

public sealed class RepositoryFactory(IMongoDbContextFactory contextFactory) : IRepositoryFactory
{
    private readonly IMongoDbContextFactory _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

    public IRepository<TDocument> Create<TDocument>(
        string? connectionName = null,
        string? databaseName = null)
    {
        return new Repository<TDocument>(_contextFactory, connectionName, databaseName);
    }
}
