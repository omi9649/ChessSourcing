using Common.Infrastructure.Configuration;
using Game.Infrastructure.DataSource;
using Game.Infrastructure.EventStore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Game.Infrastructure.ServiceInstallers;

internal sealed class PersistenceServiceInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(provider =>
        {
            var connectionString = configuration.GetConnectionString("chesssourcing-db");
            var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString)
            {
                SearchPath = "game, public"
            };

            var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionStringBuilder.ConnectionString);
            dataSourceBuilder.UseLoggerFactory(provider.GetRequiredService<ILoggerFactory>());

            return new GameDataSource(dataSourceBuilder.Build());
        });

        services.AddHostedService<GameEventStoreInitializer>();
    }
}
