using System.Reflection;
using System.Runtime.Loader;

namespace Common.Application.Extensions;

/// <summary>
/// Skanuje assembly projektów *.Application (Customers.Application, Materials.Application, itd.).
/// </summary>
public static class ApplicationAssemblyScanner
{
    public static HashSet<Assembly> GetAssemblies()
    {
        var applicationAssemblies = new HashSet<Assembly>();
        var entryAssembly = Assembly.GetEntryAssembly();

        if (entryAssembly is not null)
        {
            applicationAssemblies.Add(entryAssembly);

            foreach (var referencedAssemblyName in entryAssembly.GetReferencedAssemblies())
            {
                if (referencedAssemblyName.Name?.EndsWith(".Application", StringComparison.OrdinalIgnoreCase) == true)
                {
                    try
                    {
                        applicationAssemblies.Add(Assembly.Load(referencedAssemblyName));
                    }
                    catch
                    {
                        // Pomijamy assembly, które nie mogą być załadowane
                    }
                }
            }
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var assemblyName = assembly.GetName().Name ?? string.Empty;
            if (assemblyName.EndsWith(".Application", StringComparison.OrdinalIgnoreCase) &&
                !assemblyName.StartsWith("System", StringComparison.OrdinalIgnoreCase) &&
                !assemblyName.StartsWith("Microsoft", StringComparison.OrdinalIgnoreCase))
            {
                applicationAssemblies.Add(assembly);
            }
        }

        foreach (var path in EnumerateApplicationDllPaths())
        {
            try
            {
                var loaded = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
                var name = loaded.GetName().Name ?? string.Empty;
                if (name.EndsWith(".Application", StringComparison.OrdinalIgnoreCase) &&
                    !name.StartsWith("System", StringComparison.OrdinalIgnoreCase) &&
                    !name.StartsWith("Microsoft", StringComparison.OrdinalIgnoreCase))
                {
                    applicationAssemblies.Add(loaded);
                }
            }
            catch
            {
                // plik nie jest assembly lub nie można załadować
            }
        }

        return applicationAssemblies;
    }

    private static IEnumerable<string> EnumerateApplicationDllPaths()
    {
        var baseDir = AppContext.BaseDirectory;
        if (string.IsNullOrEmpty(baseDir) || !Directory.Exists(baseDir))
            yield break;

        foreach (var path in Directory.EnumerateFiles(baseDir, "*.Application.dll"))
            yield return path;
    }
}
