using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Matjari.Infrastructure.Persistence.Migrations.Generated;
public sealed partial class TenantAuditEvents : Migration
{
 protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0005_tenant_audit_events.sql"));
 protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0005_tenant_audit_events.down.sql"));
}
