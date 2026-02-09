using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260206_1201)]
public class DefaultDB_20260206_1201_Ingredient : Migration
{
    public override void Up()
    {
        Create.Table("Ingredient")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()
            .WithColumn("IngredientId").AsGuid().NotNullable()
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
                .WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("CreatedByUserId").AsInt32().Nullable();

        Create.UniqueConstraint("UQ_Ingredient_IngredientId")
            .OnTable("Ingredient")
            .Column("IngredientId");

        Create.Index("IX_Ingredient_IngredientName")
            .OnTable("Ingredient")
            .OnColumn("IngredientName").Ascending();

        Create.Index("IX_Ingredient_CreatedByUserId")
            .OnTable("Ingredient")
            .OnColumn("CreatedByUserId").Ascending();

        Create.ForeignKey("FK_Ingredient_CreatedByUser")
            .FromTable("Ingredient").ForeignColumn("CreatedByUserId")
            .ToTable("Users").PrimaryColumn("UserId");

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
        });
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_Ingredient_CreatedByUser").OnTable("Ingredient");
        Delete.Table("Ingredient");
    }
}
