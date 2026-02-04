using DocumentFormat.OpenXml.Drawing.Charts;
using FluentMigrator;
using Microsoft.AspNetCore.Http.HttpResults;

[Migration(20260204_1200)]
public class DefaultDB_20260204_1200_CreateRequestTable : Migration
{
    public override void Up()
    {
        Create.Table("Request")
            .WithColumn("RequestId").AsInt32().PrimaryKey().Identity()

            .WithColumn("RequestGuid").AsGuid().NotNullable()
                .WithDefault(SystemMethods.NewGuid)

            .WithColumn("RequestNo").AsString(50).NotNullable().Unique()

            .WithColumn("CreatedByUserId").AsString(50).Nullable()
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

            .WithColumn("UpdatedOn").AsDateTime().Nullable();
    }

    public override void Down()
    {
        Delete.Table("Request");
    }
}
