using FluentMigrator;
using System;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260210_1300)]
public class DefaultDB_20260210_1300_CreateFormulaTable : Migration
{
    public override void Up()
    {
        Create.Table("Formula")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()



        // Auto-generate Guid in DB
        .WithColumn("FormulaId").AsGuid().NotNullable()
            .WithDefault(SystemMethods.NewGuid)
        // RequestId must come from the Request table
        .WithColumn("RequestId").AsInt32().NotNullable()
        .WithColumn("VersionNo").AsInt32().NotNullable()
        .WithColumn("FormulaName").AsString(200).Nullable()
        .WithColumn("CreatedByUserId").AsInt32().NotNullable()
        .WithColumn("Status").AsString(30).NotNullable()
        // Audit fields
        .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithDefault(SystemMethods.CurrentUTCDateTime)
        .WithColumn("UpdatedOn").AsDateTime().Nullable()
            .WithDefault(SystemMethods.CurrentUTCDateTime);
        // FK → Request
        Create.ForeignKey("FK_Formula_Request")
            .FromTable("Formula").ForeignColumn("RequestId")
            .ToTable("Request").PrimaryColumn("Id");
        // FK → Users
        Create.ForeignKey("FK_Formula_User")
            .FromTable("Formula").ForeignColumn("CreatedByUserId")
            .ToTable("Users").PrimaryColumn("UserId");
        // Version per request unique
        Create.UniqueConstraint("UX_Formula_Request_Version")
            .OnTable("Formula")
            .Columns("RequestId", "VersionNo");
    }
    public override void Down()
    {
        Delete.ForeignKey("FK_Formula_Request").OnTable("Formula");
        Delete.ForeignKey("FK_Formula_User").OnTable("Formula");
        Delete.Table("Formula");
    }
}



