using FluentMigrator;
using System;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260210_1200)]
public class DefaultDB_20260210_1200_CreateNotificationTable : Migration
{
    public override void Up()
    {
        Create.Table("Notification")
            // internal primary key
            .WithColumn("Id").AsInt32().Identity().PrimaryKey()



        // PUBLIC GUID (shown as NotificationId)
        .WithColumn("NotificationId").AsGuid().NotNullable()
            .WithDefault(SystemMethods.NewGuid)
        .WithColumn("EventType").AsString(50).NotNullable()
        .WithColumn("RequestId").AsInt32().NotNullable()
        .WithColumn("ToUserId").AsInt32().NotNullable()
        .WithColumn("Channel").AsString(20).NotNullable()
            .WithDefaultValue("InApp")
        .WithColumn("Message").AsString(int.MaxValue).NotNullable()
            //.WithColumn("Status").AsString(20).NotNullable() // Changed back to string
            //   .WithDefaultValue("Queued") // Optional default

            .WithColumn("Status").AsInt32().NotNullable().WithDefaultValue(1) // Default Draft


        .WithColumn("SentOn").AsDateTime().Nullable()
        .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithDefault(SystemMethods.CurrentUTCDateTime);
        // FK → Request
        Create.ForeignKey("FK_Notification_Request")
            .FromTable("Notification").ForeignColumn("RequestId")
            .ToTable("Request").PrimaryColumn("Id");
        // FK → Users
        Create.ForeignKey("FK_Notification_User")
            .FromTable("Notification").ForeignColumn("ToUserId")
            .ToTable("Users").PrimaryColumn("UserId");
        // UNIQUE GUID
        Create.UniqueConstraint("UQ_Notification_NotificationId")
            .OnTable("Notification")
            .Column("NotificationId");
    }
    public override void Down()
    {
        Delete.ForeignKey("FK_Notification_Request").OnTable("Notification");
        Delete.ForeignKey("FK_Notification_User").OnTable("Notification");
        Delete.Table("Notification");
    }
}