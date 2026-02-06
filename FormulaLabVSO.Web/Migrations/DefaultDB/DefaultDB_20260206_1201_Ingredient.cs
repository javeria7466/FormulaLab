/*namespace FormulaLabVSO.Migrations.DefaultDB;

public class DefaultDB_20260206_1201_Ingredient
{
}*/
using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, Migration(20260206_1201)]
public class DefaultDB_20260206_1201_Ingredient : Migration
{
    public override void Up()
    {
        // Create Ingredient table
        Create.Table("Ingredient")
            // Keys
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("IngredientId").AsGuid().NotNullable()
                .WithDefault(SystemMethods.NewGuid)

            // Business fields
            .WithColumn("IngredientName").AsString(200).NotNullable()
            .WithColumn("CASNumber").AsString(50).Nullable()
            .WithColumn("Family").AsString(100).Nullable()
            .WithColumn("SubFamily").AsString(100).Nullable()
            .WithColumn("Origin").AsString(100).Nullable()
            .WithColumn("SupplierName").AsString(200).Nullable()
            .WithColumn("IngredientType").AsString(100).Nullable()
            .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)

            // Audit (only required ones)
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("CreatedByUserId").AsInt32().Nullable();

        // Constraints
        Create.UniqueConstraint("UQ_Ingredient_IngredientId")
            .OnTable("Ingredient")
            .Column("IngredientId");

        Create.Index("IX_Ingredient_IngredientName")
            .OnTable("Ingredient")
            .OnColumn("IngredientName").Ascending();

        // Seed one initial record
        Insert.IntoTable("Ingredient").Row(new
        {
            IngredientName = "Vanillin",
            CASNumber = "121-33-5",
            Family = "Aromatics",
            SubFamily = "Vanilla",
            Origin = "Natural",
            SupplierName = "Demo Supplier",
            IngredientType = "Flavor",
            IsActive = true
            // CreatedOn → auto by DB
            // CreatedByUserId → NULL (will be filled later from UI)
        });
    }

    public override void Down()
    {
        Delete.Table("Ingredient");
    }
}

