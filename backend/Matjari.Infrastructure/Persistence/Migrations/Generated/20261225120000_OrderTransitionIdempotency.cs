using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Matjari.Infrastructure.Persistence.Migrations.Generated;

public sealed partial class OrderTransitionIdempotency : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0012_order_transition_idempotency.sql"));

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0012_order_transition_idempotency.down.sql"));
}
