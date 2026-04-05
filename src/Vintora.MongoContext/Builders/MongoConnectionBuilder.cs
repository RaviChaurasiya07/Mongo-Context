using Vintora.MongoContext.Options;

namespace Vintora.MongoContext.Builders;

public sealed class MongoConnectionBuilder
{
    private readonly List<MongoDatabase> _databases = [];

    internal MongoConnectionBuilder(string name, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        Name = name;
        ConnectionString = connectionString;
    }

    public string Name { get; }

    public string ConnectionString { get; }

    public bool IsDefault { get; private set; }

    public MongoConnectionBuilder AsDefault()
    {
        IsDefault = true;
        return this;
    }

    public MongoConnectionBuilder AddDatabase(string name, bool isDefault = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _databases.Add(new MongoDatabase
        {
            Name = name,
            IsDefault = isDefault
        });

        return this;
    }

    internal MongoConnection Build()
    {
        return new MongoConnection
        {
            Name = Name,
            ConnectionString = ConnectionString,
            IsDefault = IsDefault,
            Databases = [.. _databases]
        };
    }
}
