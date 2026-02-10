
using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260210_1155)]
public class DefaultDB_20260210_1155_IngredientStock : Migration
{
    public override void Up()
    {
        Create.Table("IngredientStock")
            .WithColumn("StockId").AsInt32().PrimaryKey().Identity()

            .WithColumn("IngredientId").AsInt32().NotNullable()
            .WithColumn("IngredientCode").AsString(30).NotNullable()

            .WithColumn("Barcode").AsString(50).NotNullable()
            .WithColumn("BatchNo").AsString(50).NotNullable()
            .WithColumn("Location").AsString(100).NotNullable()

            .WithColumn("QtyOnHand").AsDecimal(12, 3).NotNullable().WithDefaultValue(0)
            .WithColumn("UoM").AsString(10).NotNullable().WithDefaultValue("ml")

            .WithColumn("RealCostPerKg").AsDecimal(12, 2).NotNullable().WithDefaultValue(0)
            .WithColumn("InternalCostPerKg").AsDecimal(12, 2).NotNullable().WithDefaultValue(0)

            .WithColumn("ReceivedDate").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("ExpiryDate").AsDateTime().Nullable();

        Create.ForeignKey("FK_IngredientStock_Ingredient")
            .FromTable("IngredientStock").ForeignColumn("IngredientId")
            .ToTable("Ingredient").PrimaryColumn("Id");

        Create.UniqueConstraint("UQ_IngredientStock_Ingredient_Batch_Location")
            .OnTable("IngredientStock")
            .Columns("IngredientId", "BatchNo", "Location");

        Create.Index("IX_IngredientStock_IngredientId")
            .OnTable("IngredientStock")
            .OnColumn("IngredientId").Ascending();

        Create.Index("IX_IngredientStock_IngredientCode")
            .OnTable("IngredientStock")
            .OnColumn("IngredientCode").Ascending();

        Create.Index("IX_IngredientStock_Barcode")
            .OnTable("IngredientStock")
            .OnColumn("Barcode").Ascending();
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_IngredientStock_Ingredient").OnTable("IngredientStock");
        Delete.Table("IngredientStock");
    }
}
