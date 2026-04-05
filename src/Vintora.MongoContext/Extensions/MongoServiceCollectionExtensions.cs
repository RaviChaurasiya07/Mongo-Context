using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Vintora.MongoContext.Abstraction;
using Vintora.MongoContext.Builders;
using Vintora.MongoContext.Context;
using Vintora.MongoContext.Options;
using Vintora.MongoContext.Repositories;

namespace Vintora.MongoContext.Extensions;

public static class MongoServiceCollectionExtensions
{
    public static IServiceCollection AddMongoContext(
        this IServiceCollection services,
        Action<MongoOptionBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var builder = new MongoOptionBuilder();
        configure(builder);
        var options = builder.Build();

        services.AddSingleton<IOptions<MongoDbOptions>>(Microsoft.Extensions.Options.Options.Create(options));
        services.TryAddSingleton<IMongoDbContextFactory, MongoDbContextFactory>();
        services.TryAddSingleton<IRepositoryFactory, RepositoryFactory>();
        services.TryAddTransient(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }
}
