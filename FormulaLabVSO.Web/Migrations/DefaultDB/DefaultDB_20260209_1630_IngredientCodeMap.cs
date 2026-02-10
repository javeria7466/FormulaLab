/*namespace FormulaLabVSO.Migrations.DefaultDB;

public class DefaultDB_20260209_1630_IngredientCodeMap
{
}
*/


using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260209_1630)]
public class DefaultDB_20260209_1630_IngredientCodeMap : Migration
{
    public override void Up()
    {
        Create.Table("IngredientCodeMap")
            .WithColumn("CodeMapId").AsInt32().PrimaryKey().Identity()
            .WithColumn("IngredientCode").AsString(30).NotNullable()
            .WithColumn("IngredientId").AsInt32().NotNullable()
            .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.UniqueConstraint("UQ_IngredientCodeMap_IngredientCode")
            .OnTable("IngredientCodeMap")
            .Column("IngredientCode");

        Create.UniqueConstraint("UQ_IngredientCodeMap_IngredientId")
            .OnTable("IngredientCodeMap")
            .Column("IngredientId");

        Create.ForeignKey("FK_IngredientCodeMap_Ingredient")
            .FromTable("IngredientCodeMap").ForeignColumn("IngredientId")
            .ToTable("Ingredient").PrimaryColumn("Id");

        Create.Index("IX_IngredientCodeMap_IngredientId")
            .OnTable("IngredientCodeMap")
            .OnColumn("IngredientId").Ascending();
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_IngredientCodeMap_Ingredient").OnTable("IngredientCodeMap");
        Delete.Table("IngredientCodeMap");
    }
}
