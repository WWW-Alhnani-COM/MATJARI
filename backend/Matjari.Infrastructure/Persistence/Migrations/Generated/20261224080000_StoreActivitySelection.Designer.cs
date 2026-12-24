using Matjari.Domain.Catalog;
using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Matjari.Infrastructure.Persistence.Migrations.Generated;
[DbContext(typeof(MatjariDbContext))]
[Migration("20261224080000_StoreActivitySelection")]
public sealed partial class StoreActivitySelection
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        MatjariDbContextModelSnapshot.BuildSnapshotModel(modelBuilder);
}
