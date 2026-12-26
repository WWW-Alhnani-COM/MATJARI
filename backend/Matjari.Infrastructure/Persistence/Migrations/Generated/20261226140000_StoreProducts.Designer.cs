using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Matjari.Infrastructure.Persistence.Migrations.Generated;

[DbContext(typeof(MatjariDbContext))]
[Migration("20261226140000_StoreProducts")]
public sealed partial class StoreProducts
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        MatjariDbContextModelSnapshot.BuildSnapshotModel(modelBuilder);
}
