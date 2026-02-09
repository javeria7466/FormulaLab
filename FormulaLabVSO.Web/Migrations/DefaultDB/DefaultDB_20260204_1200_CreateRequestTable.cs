using FluentMigrator;
using System;

namespace FormulaLabVSO.Migrations.DefaultDB
{
    [DefaultDB, MigrationKey(20260204_1200)]
    public class DefaultDB_20260204_1200_CreateRequestTable : Migration
    {
        public override void Up()
        {
            Create.Table("Request")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()

                .WithColumn("RequestId").AsGuid().NotNullable()
                    .WithDefault(SystemMethods.NewGuid)

                .WithColumn("RequestNo").AsString(50).NotNullable().Unique()

                // 🟢 INT FK to Users
                .WithColumn("CreatedByUserId").AsInt32().Nullable()

                .WithColumn("CustomerName").AsString(200).Nullable()
                .WithColumn("InspirationName").AsString(200).Nullable()
                .WithColumn("InspirationLinks").AsString(int.MaxValue).Nullable()
                .WithColumn("FinalApplication").AsString(int.MaxValue).Nullable()
                .WithColumn("TargetPricePoint").AsDecimal(18, 2).Nullable()
                .WithColumn("RequestedVolumeML").AsDecimal(18, 2).Nullable()
                .WithColumn("NotesFromSales").AsString(int.MaxValue).Nullable()
                .WithColumn("Status").AsString(50).Nullable()

                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                    .WithDefault(SystemMethods.CurrentUTCDateTime)

                .WithColumn("UpdatedOn").AsDateTime().Nullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime);

            // 🟢 Foreign key to Users table
            Create.ForeignKey("FK_Request_CreatedByUser")
                .FromTable("Request").ForeignColumn("CreatedByUserId")
                .ToTable("Users").PrimaryColumn("UserId");
        }

        public override void Down()
        {
            Delete.ForeignKey("FK_Request_CreatedByUser").OnTable("Request");
            Delete.Table("Request");
        }
    }
}
