using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Matjari.Infrastructure.Persistence.Migrations.Generated;
public sealed partial class OnePrimaryStorePerUser : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0004_one_primary_store_per_user.sql"));
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(SqlMigrationResource.Read("Matjari.Infrastructure.Migrations.0004_one_primary_store_per_user.down.sql"));
}
