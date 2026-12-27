using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Matjari.Infrastructure.Persistence.Migrations.Generated;

/// <summary>Marks merchant contact and delivery onboarding as optional recommendations.</summary>
public sealed partial class OptionalContactDelivery : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0018_optional_contact_delivery.sql"));

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0018_optional_contact_delivery.down.sql"));
}
