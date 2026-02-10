using DocumentFormat.OpenXml.Drawing.Charts;
using FluentMigrator;
using Microsoft.AspNetCore.Http.HttpResults;

[DefaultDB, MigrationKey(20260210_1901)]
public class DefaultDB_20260210_1901_CreateFormulaLineTable : Migration
{
    public override void Up()
    {
        Create.Table("FormulaLine")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()

            // Public GUID
            .WithColumn("FormulaLineId").AsGuid().NotNullable()
                .WithDefault(SystemMethods.NewGuid)

            // FK → Formula (INT PK)
            .WithColumn("FormulaId").AsInt32().NotNullable()

            // Better FK design: link to IngredientCodeMap
            .WithColumn("IngredientCodeMapId").AsInt32().NotNullable()

            .WithColumn("QtyFor100ml").AsDecimal(10, 2).NotNullable()
            .WithColumn("NoteType").AsString(50).Nullable()
            .WithColumn("LineOrder").AsInt32().NotNullable();

        Create.ForeignKey("FK_FormulaLine_Formula")
            .FromTable("FormulaLine").ForeignColumn("FormulaId")
            .ToTable("Formula").PrimaryColumn("Id")
            .OnDeleteOrUpdate(System.Data.Rule.Cascade);

        Create.ForeignKey("FK_FormulaLine_IngredientCodeMap")
            .FromTable("FormulaLine").ForeignColumn("IngredientCodeMapId")
            .ToTable("IngredientCodeMap").PrimaryColumn("CodeMapId");

        Create.UniqueConstraint("UQ_FormulaLine_FormulaLineId")
            .OnTable("FormulaLine")
            .Column("FormulaLineId");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_FormulaLine_Formula").OnTable("FormulaLine");
        Delete.ForeignKey("FK_FormulaLine_IngredientCodeMap").OnTable("FormulaLine");
        Delete.Table("FormulaLine");
    }
}
