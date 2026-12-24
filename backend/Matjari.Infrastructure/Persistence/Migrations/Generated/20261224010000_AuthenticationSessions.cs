using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Matjari.Infrastructure.Persistence.Migrations.Generated;
public sealed partial class AuthenticationSessions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0002_authentication_sessions.sql"));
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0002_authentication_sessions.down.sql"));
}
