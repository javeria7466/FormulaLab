using FluentMigrator;
using System;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260210_1800)]
public class DefaultDB_20260210_1800_CreateWorkOrderTable : Migration
{
    public override void Up()
    {
        Create.Table("WorkOrder")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()

            // public GUID
            .WithColumn("WorkOrderId").AsGuid().NotNullable()
                .WithDefault(SystemMethods.NewGuid)

            .WithColumn("RequestId").AsInt32().NotNullable()
            .WithColumn("FormulaId").AsInt32().NotNullable()

            .WithColumn("RequestedVolumeMl").AsDecimal(10, 2).NotNullable()
            .WithColumn("AssignedToUserId").AsInt32().Nullable()

            .WithColumn("Status").AsString(30).NotNullable()
                .WithDefaultValue("Created")

            .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime);

        // FKs
        Create.ForeignKey("FK_WorkOrder_Request")
            .FromTable("WorkOrder").ForeignColumn("RequestId")
            .ToTable("Request").PrimaryColumn("Id");

        Create.ForeignKey("FK_WorkOrder_Formula")
            .FromTable("WorkOrder").ForeignColumn("FormulaId")
            .ToTable("Formula").PrimaryColumn("Id");

        Create.ForeignKey("FK_WorkOrder_User")
            .FromTable("WorkOrder").ForeignColumn("AssignedToUserId")
            .ToTable("Users").PrimaryColumn("UserId");

        Create.UniqueConstraint("UQ_WorkOrder_WorkOrderId")
            .OnTable("WorkOrder")
            .Column("WorkOrderId");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_WorkOrder_Request").OnTable("WorkOrder");
        Delete.ForeignKey("FK_WorkOrder_Formula").OnTable("WorkOrder");
        Delete.ForeignKey("FK_WorkOrder_User").OnTable("WorkOrder");
        Delete.Table("WorkOrder");
    }
}
