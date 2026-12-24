using Microsoft.EntityFrameworkCore.Migrations;

namespace Matjari.Infrastructure.Persistence.Migrations.Generated;

public sealed partial class SnapshotReconciliation : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(name: "IX_store_ownerships_user_id", table: "store_ownerships", column: "user_id");
        migrationBuilder.CreateIndex(name: "IX_store_memberships_user_id", table: "store_memberships", column: "user_id");
        migrationBuilder.CreateIndex(name: "IX_role_permissions_permission_id", table: "role_permissions", column: "permission_id");
        migrationBuilder.CreateIndex(name: "IX_membership_roles_store_id_role_id", table: "membership_roles", columns: new[] { "store_id", "role_id" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_store_ownerships_user_id", table: "store_ownerships");
        migrationBuilder.DropIndex(name: "IX_store_memberships_user_id", table: "store_memberships");
        migrationBuilder.DropIndex(name: "IX_role_permissions_permission_id", table: "role_permissions");
        migrationBuilder.DropIndex(name: "IX_membership_roles_store_id_role_id", table: "membership_roles");
    }
}
