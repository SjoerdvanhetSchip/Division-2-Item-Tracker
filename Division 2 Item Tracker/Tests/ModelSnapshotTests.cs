using Division_2_Item_Tracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Division_2_Item_Tracker.Tests;

public sealed class ModelSnapshotTests
{
    [Fact]
    public void Snapshot_MatchesTheCurrentModel()
    {
        DbContextOptions<ItemTrackerDbContext> options = new DbContextOptionsBuilder<ItemTrackerDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        using ItemTrackerDbContext db = new(options);

        Type snapshotType = typeof(ItemTrackerDbContext).Assembly.GetType(
            "Division_2_Item_Tracker.Data.Migrations.ItemTrackerDbContextModelSnapshot")!;
        ModelSnapshot snapshot = (ModelSnapshot)Activator.CreateInstance(snapshotType)!;
        IModelRuntimeInitializer initializer = db.GetService<IModelRuntimeInitializer>();
        IModel snapshotModel = initializer.Initialize(((IMutableModel)snapshot.Model).FinalizeModel());
        IModel model = db.GetService<IDesignTimeModel>().Model;

        IMigrationsModelDiffer differ = db.GetService<IMigrationsModelDiffer>();
        IReadOnlyList<MigrationOperation> operations = differ.GetDifferences(
            snapshotModel.GetRelationalModel(),
            model.GetRelationalModel());

        string report = string.Join(
            Environment.NewLine,
            operations.Select(Describe));
        Assert.True(operations.Count == 0, $"Pending model changes:{Environment.NewLine}{report}");
    }

    private static string Describe(MigrationOperation operation) => operation switch
    {
        DropIndexOperation dropIndex =>
            $"{dropIndex.GetType().Name}: table={dropIndex.Table} name={dropIndex.Name}",
        AlterColumnOperation alterColumn =>
            $"{alterColumn.GetType().Name}: table={alterColumn.Table} name={alterColumn.Name} " +
            $"type={alterColumn.ColumnType} nullable={alterColumn.IsNullable} maxLength={alterColumn.MaxLength} " +
            $"oldType={alterColumn.OldColumn?.ColumnType} oldNullable={alterColumn.OldColumn?.IsNullable} " +
            $"oldMaxLength={alterColumn.OldColumn?.MaxLength}",
        _ => operation.GetType().Name
    };
}
