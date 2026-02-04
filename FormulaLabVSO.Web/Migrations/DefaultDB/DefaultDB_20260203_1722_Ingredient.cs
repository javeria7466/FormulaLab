/*namespace FormulaLabVSO.Migrations.DefaultDB;

public class DefaultDB_20260203_1722_Ingredient
{
}*/

using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260203_1722)]
public class DefaultDB_20260203_1722_Ingredient : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("Ingredient")
    .WithColumn("IngredientIntId").AsInt32().Identity().NotNullable()
    .WithColumn("IngredientGuid").AsGuid().NotNullable()
        .WithDefault(SystemMethods.NewGuid)

    .WithColumn("IngredientName").AsString(200).NotNullable()
    .WithColumn("CASNumber").AsString(50).Nullable()
    .WithColumn("Family").AsString(100).Nullable()
    .WithColumn("SubFamily").AsString(100).Nullable()
    .WithColumn("Origin").AsString(100).Nullable()
    .WithColumn("SupplierName").AsString(200).Nullable()
    .WithColumn("IngredientType").AsString(100).Nullable()
    .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)
    .WithColumn("CreatedOn").AsDateTime().NotNullable()
        .WithDefault(SystemMethods.CurrentDateTime);
        

        // Primary key on INT
        Create.PrimaryKey("PK_Ingredient")
            .OnTable("Ingredient")
            .Column("IngredientIntId");

        // Unique constraint on GUID
        Create.UniqueConstraint("UQ_Ingredient_Guid")
            .OnTable("Ingredient")
            .Column("IngredientGuid");

    }
}

