using System.Reflection;

namespace Matjari.Infrastructure.Persistence.Migrations;

internal static class SqlMigrationResource
{
    public static string Read(string resourceName)
    {
        using var stream = typeof(SqlMigrationResource).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded SQL migration resource '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
