using Microsoft.Extensions.Configuration;

namespace Common.Infrastructure.Configuration;

/// <summary>
/// Odczyt <c>ConnectionStrings:DefaultConnection</c> z pierwszego znalezionego <c>appsettings.json</c>
/// (przeszukanie katalogu bieżącego i katalogów nadrzędnych) albo ze zmiennej <c>ConnectionStrings__DefaultConnection</c>.
/// </summary>
public static class AppSettingsConnectionString
{
    public static string? TryGetDefaultConnection()
    {
        var env = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        if (!string.IsNullOrWhiteSpace(env))
            return env;

        foreach (var root in EnumerateSearchRoots())
        {
            var jsonPath = Path.Combine(root, "appsettings.json");
            if (!File.Exists(jsonPath))
                continue;

            try
            {
                var cfg = new ConfigurationBuilder()
                    .SetBasePath(root)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();
                var cs = cfg.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrWhiteSpace(cs))
                    return cs;
            }
            catch
            {
                // kolejny katalog
            }
        }

        return null;
    }

    private static IEnumerable<string> EnumerateSearchRoots()
    {
        yield return Directory.GetCurrentDirectory();
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (var i = 0; i < 16 && dir is not null; i++)
        {
            yield return dir.FullName;
            dir = dir.Parent;
        }
    }
}
