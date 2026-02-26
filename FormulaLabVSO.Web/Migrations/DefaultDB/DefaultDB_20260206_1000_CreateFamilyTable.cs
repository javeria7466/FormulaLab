using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260206_1000)]
public class DefaultDB_20260206_1000_Family : Migration
{
    public override void Up()
    {

        if (!Schema.Table("Family").Exists())
        {
            Create.Table("Family")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn("FamilyId").AsGuid().NotNullable().WithDefault(SystemMethods.NewGuid)
                .WithColumn("FamilyName").AsString(200).NotNullable()
                .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)
                .WithColumn("CreatedOn").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);
        }
    }

    public override void Down()
    {
        if (Schema.Table("Family").Exists())
            Delete.Table("Family");
    }
}