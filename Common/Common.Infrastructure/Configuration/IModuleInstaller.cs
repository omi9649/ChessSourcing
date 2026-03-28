using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Infrastructure.Configuration;

public interface IModuleInstaller
{
    void Install(IServiceCollection services, IConfiguration configuration);
}
