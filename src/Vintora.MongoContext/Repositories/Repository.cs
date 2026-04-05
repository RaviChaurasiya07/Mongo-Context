using System.Linq.Expressions;
using MongoDB.Driver;
using Vintora.MongoContext.Abstraction;

namespace Vintora.MongoContext.Repositories;

public sealed class Repository<TDocument> : IRepository<TDocument>
{
    public Repository(
        IMongoDbContextFactory contextFactory,
        string? connectionName = null,
        string? databaseName = null)
    {
        ArgumentNullException.ThrowIfNull(contextFactory);
        Collection = contextFactory.GetCollection<TDocument>(connectionName, databaseName);
    }

    public IMongoCollection<TDocument> Collection { get; }

    public Task<List<TDocument>> FilterByAsync(
        Expression<Func<TDocument, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        return Collection.Find(filter).ToListAsync(cancellationToken);
    }

    public async Task<TDocument?> FirstOrDefaultAsync(
        Expression<Func<TDocument, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public Task InsertAsync(TDocument document, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Collection.InsertOneAsync(document, cancellationToken: cancellationToken);
    }

    public Task ReplaceOneAsync(
        Expression<Func<TDocument, bool>> filter,
        TDocument document,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        return Collection.ReplaceOneAsync(filter, document, cancellationToken: cancellationToken);
    }

    public Task DeleteOneAsync(
        Expression<Func<TDocument, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        return Collection.DeleteOneAsync(filter, cancellationToken);
    }
}
