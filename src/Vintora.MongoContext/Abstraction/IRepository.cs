using System.Linq.Expressions;
using MongoDB.Driver;

namespace Vintora.MongoContext.Abstraction;

public interface IRepository<TDocument>
{
    IMongoCollection<TDocument> Collection { get; }

    Task<List<TDocument>> FilterByAsync(
        Expression<Func<TDocument, bool>> filter,
        CancellationToken cancellationToken = default);

    Task<TDocument?> FirstOrDefaultAsync(
        Expression<Func<TDocument, bool>> filter,
        CancellationToken cancellationToken = default);

    Task InsertAsync(TDocument document, CancellationToken cancellationToken = default);

    Task ReplaceOneAsync(
        Expression<Func<TDocument, bool>> filter,
        TDocument document,
        CancellationToken cancellationToken = default);

    Task DeleteOneAsync(
        Expression<Func<TDocument, bool>> filter,
        CancellationToken cancellationToken = default);
}
