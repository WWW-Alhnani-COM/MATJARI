using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Matjari.Infrastructure.Tenancy;

namespace Matjari.Infrastructure.Persistence;

public sealed class MatjariDbContextFactory : IDesignTimeDbContextFactory<MatjariDbContext>
{
    public MatjariDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("MATJARI_DB_CONNECTION")
            ?? "Host=localhost;Port=5432;Database=matjari;Username=matjari;Password=local-development-only";

        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new MatjariDbContext(options, new TenantContext());
    }
}
