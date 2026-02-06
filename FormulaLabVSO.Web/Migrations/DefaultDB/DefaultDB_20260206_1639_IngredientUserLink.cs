/*namespace FormulaLabVSO.Migrations.DefaultDB;

public class DefaultDB_20260206_1639_IngredientUserLink
{
}*/
using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260206_1639)]
public class DefaultDB_20260206_1639_IngredientCreatedByUserLink : Migration
{
    public override void Up()
    {
        if (!Schema.Table("Ingredient").Column("CreatedByUserId").Exists())
        {
            Alter.Table("Ingredient")
                .AddColumn("CreatedByUserId").AsInt32().Nullable();

            Create.ForeignKey("FK_Ingredient_CreatedByUser")
                .FromTable("Ingredient").ForeignColumn("CreatedByUserId")
                .ToTable("Users").PrimaryColumn("UserId");
        }
    }

    public override void Down()
    {
        if (Schema.Table("Ingredient").Column("CreatedByUserId").Exists())
        {
            Delete.ForeignKey("FK_Ingredient_CreatedByUser").OnTable("Ingredient");
            Delete.Column("CreatedByUserId").FromTable("Ingredient");
        }
    }
}

