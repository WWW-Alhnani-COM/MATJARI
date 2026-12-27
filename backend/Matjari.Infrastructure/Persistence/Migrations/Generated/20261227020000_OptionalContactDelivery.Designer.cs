using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Persistence.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Matjari.Infrastructure.Persistence.Migrations.Generated;

[DbContext(typeof(MatjariDbContext))]
[Migration("20261227020000_OptionalContactDelivery")]
public sealed partial class OptionalContactDelivery
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder) =>
        MatjariDbContextModelSnapshot.BuildSnapshotModel(modelBuilder);
}
