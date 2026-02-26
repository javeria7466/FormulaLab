using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260206_1150)]
public class DefaultDB_20260206_1150_SubFamily : Migration
{
    public override void Up()
    {
        if (!Schema.Table("SubFamily").Exists())
        {
            Create.Table("SubFamily")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn("SubFamilyId").AsGuid().NotNullable()
                    .WithDefault(SystemMethods.NewGuid)
                .WithColumn("FamilyId").AsInt32().NotNullable()
                .WithColumn("SubFamilyName").AsString(100).NotNullable()
                .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                    .WithDefault(SystemMethods.CurrentUTCDateTime);

            // FK to Family table
            Create.ForeignKey("FK_SubFamily_Family")
                .FromTable("SubFamily").ForeignColumn("FamilyId")
                .ToTable("Family").PrimaryColumn("Id");
        }
    }

    public override void Down()
    {
        if (Schema.Table("SubFamily").Exists())
        {
            Delete.ForeignKey("FK_SubFamily_Family").OnTable("SubFamily");
            Delete.Table("SubFamily");
        }
    }
}