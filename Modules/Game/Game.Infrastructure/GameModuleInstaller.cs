using Common.Infrastructure.Configuration;
using Common.Infrastructure.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Game.Infrastructure;

internal sealed class GameModuleInstaller : IModuleInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration) =>
        services.InstallServicesFromAssemblies(configuration, AssemblyReference.Assembly);
}
