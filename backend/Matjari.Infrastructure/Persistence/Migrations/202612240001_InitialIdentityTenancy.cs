using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Matjari.Infrastructure.Persistence;

[DbContext(typeof(MatjariDbContext))]
[Migration("202612240001_InitialIdentityTenancy")]
public sealed class InitialIdentityTenancy : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0001_identity_tenancy.sql"));
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0001_identity_tenancy.down.sql"));
    }
}
