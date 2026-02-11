using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260211_1500)]
public class DefaultDB_20260211_1500_CreateWorkOrderLineTable : Migration
{
    public override void Up()
    {
        Create.Table("WorkOrderLine")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()

            // Public GUID
            .WithColumn("WorkOrderLineId").AsGuid().NotNullable()
                .WithDefault(SystemMethods.NewGuid)

            // Parent Work Order
            .WithColumn("WorkOrderId").AsInt32().NotNullable()

            // Link back to planned formula line (traceability)
            .WithColumn("FormulaLineId").AsInt32().Nullable()

            // Ingredient actually used
            .WithColumn("IngredientCodeMapId").AsInt32().NotNullable()

            // Actual scaled quantity poured
            .WithColumn("QtyMlScaled").AsDecimal(10, 2).NotNullable()

            // Optional stock tracking code
            .WithColumn("StockIdUsed").AsString(50).Nullable()

            // Who poured
            .WithColumn("PouredByUserId").AsInt32().Nullable()

            // When poured
            .WithColumn("PouredOn").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)

            // Status at line level (Measured, Replaced, Wasted, etc.)
            .WithColumn("WorkOrderStatus").AsString(30).NotNullable()
                .WithDefaultValue("Measured");

        // ================== FOREIGN KEYS ==================

        Create.ForeignKey("FK_WorkOrderLine_WorkOrder")
            .FromTable("WorkOrderLine").ForeignColumn("WorkOrderId")
            .ToTable("WorkOrder").PrimaryColumn("Id")
            .OnDeleteOrUpdate(System.Data.Rule.Cascade);

        Create.ForeignKey("FK_WorkOrderLine_FormulaLine")
            .FromTable("WorkOrderLine").ForeignColumn("FormulaLineId")
            .ToTable("FormulaLine").PrimaryColumn("Id");

        Create.ForeignKey("FK_WorkOrderLine_IngredientCodeMap")
            .FromTable("WorkOrderLine").ForeignColumn("IngredientCodeMapId")
            .ToTable("IngredientCodeMap").PrimaryColumn("CodeMapId");

        Create.ForeignKey("FK_WorkOrderLine_User")
            .FromTable("WorkOrderLine").ForeignColumn("PouredByUserId")
            .ToTable("Users").PrimaryColumn("UserId");

        // ================== INDEXES ==================

        Create.Index("IX_WorkOrderLine_WorkOrderId")
            .OnTable("WorkOrderLine").OnColumn("WorkOrderId");

        Create.Index("IX_WorkOrderLine_IngredientCodeMapId")
            .OnTable("WorkOrderLine").OnColumn("IngredientCodeMapId");

        Create.Index("IX_WorkOrderLine_FormulaLineId")
            .OnTable("WorkOrderLine").OnColumn("FormulaLineId");

        Create.UniqueConstraint("UQ_WorkOrderLine_WorkOrderLineId")
            .OnTable("WorkOrderLine")
            .Column("WorkOrderLineId");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_WorkOrderLine_WorkOrder").OnTable("WorkOrderLine");
        Delete.ForeignKey("FK_WorkOrderLine_FormulaLine").OnTable("WorkOrderLine");
        Delete.ForeignKey("FK_WorkOrderLine_IngredientCodeMap").OnTable("WorkOrderLine");
        Delete.ForeignKey("FK_WorkOrderLine_User").OnTable("WorkOrderLine");

        Delete.Table("WorkOrderLine");
    }
}

