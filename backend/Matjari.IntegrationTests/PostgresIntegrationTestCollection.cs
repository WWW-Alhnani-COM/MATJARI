using Xunit;

namespace Matjari.IntegrationTests;

/// <summary>
/// PostgreSQL integration tests share one database and must not run migrations concurrently.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class PostgresIntegrationTestCollection
{
    public const string Name = "PostgreSQL integration";
}
