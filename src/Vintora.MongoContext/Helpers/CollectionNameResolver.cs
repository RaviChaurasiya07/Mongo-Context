using Vintora.MongoContext.Attributes;

namespace Vintora.MongoContext.Helpers;

public static class CollectionNameResolver
{
    public static string Resolve<TDocument>()
    {
        return Resolve(typeof(TDocument));
    }

    public static string Resolve(Type documentType)
    {
        ArgumentNullException.ThrowIfNull(documentType);

        var attribute = documentType.GetCustomAttributes(typeof(BsonCollectionAttribute), false)
            .OfType<BsonCollectionAttribute>()
            .FirstOrDefault();

        if (attribute is not null)
        {
            return attribute.Name;
        }

        return documentType.Name;
    }
}
