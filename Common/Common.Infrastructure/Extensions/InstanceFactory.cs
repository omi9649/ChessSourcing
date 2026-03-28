using System.Reflection;

namespace Common.Infrastructure.Extensions;

internal static class InstanceFactory
{
    internal static IEnumerable<T> CreateFromAssemblies<T>(params Assembly[] assemblies) =>
        assemblies
            .SelectMany(a => a.DefinedTypes)
            .Where(IsAssignableToType<T>)
            .Select(Activator.CreateInstance)
            .Cast<T>();

    private static bool IsAssignableToType<T>(TypeInfo typeInfo) =>
        typeof(T).IsAssignableFrom(typeInfo) && typeInfo is { IsInterface: false, IsAbstract: false };
}
