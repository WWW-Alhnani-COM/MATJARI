using Xunit;

namespace Matjari.IntegrationTests;

/// <summary>
/// PostgreSQL integration tests share one database and must not run migrations concurrently.
/// </summary>
[CollectionDefinition("PostgreSQL integration", DisableParallelization = true)]
public sealed class PostgresIntegrationTestCollection
{
}
