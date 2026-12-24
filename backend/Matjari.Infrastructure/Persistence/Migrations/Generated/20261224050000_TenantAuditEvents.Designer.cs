using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Matjari.Infrastructure.Persistence.Migrations.Generated;
[DbContext(typeof(MatjariDbContext))]
[Migration("20261224050000_TenantAuditEvents")]
public sealed partial class TenantAuditEvents
{
 protected override void BuildTargetModel(ModelBuilder modelBuilder) => MatjariDbContextModelSnapshot.BuildSnapshotModel(modelBuilder);
}
