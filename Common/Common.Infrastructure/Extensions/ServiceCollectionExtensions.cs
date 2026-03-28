using System;
using System.Reflection;
using Common.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection InstallServicesFromAssemblies(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] assemblies)
    {
        foreach (var serviceInstaller in InstanceFactory.CreateFromAssemblies<IServiceInstaller>(assemblies))
        {
            serviceInstaller.Install(services, configuration);
        }

        return services;
    }

    public static IServiceCollection InstallModulesFromAssemblies(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] assemblies)
    {
        foreach (var moduleInstaller in InstanceFactory.CreateFromAssemblies<IModuleInstaller>(assemblies))
        {
            moduleInstaller.Install(services, configuration);
        }
        
        return services;
    }
}
