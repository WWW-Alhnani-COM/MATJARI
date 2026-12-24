using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Matjari.Infrastructure.Persistence.Migrations.Generated;
[DbContext(typeof(MatjariDbContext))]
[Migration("20261224010000_AuthenticationSessions")]
public sealed partial class AuthenticationSessions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0002_authentication_sessions.sql"));
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0002_authentication_sessions.down.sql"));
}
