using FluentMigrator;
using System;
namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260210_1601)]
public class DefaultDB_20260210_1601_CreateSurveyTable : Migration
{


    public override void Up()
    {
        Create.Table("Survey")

            // Internal Primary Key
            .WithColumn("Id").AsInt32().Identity().PrimaryKey()

            // Public GUID Identifier (no DB default — generated in app)
            .WithColumn("SurveyId").AsGuid().NotNullable()
            .WithDefault(SystemMethods.NewGuid)

            // Foreign Keys
            .WithColumn("RequestId").AsInt32().NotNullable()
            .WithColumn("FormulaId").AsInt32().Nullable()

            // Survey Details
            .WithColumn("SurveyUrlToken").AsString(80).NotNullable()
            .WithColumn("NotesToDisclose").AsString(int.MaxValue).Nullable()

            .WithColumn("Status").AsInt32().NotNullable().WithDefaultValue(1) // Default Draft

            // Sent timestamp (set when survey is sent)
            .WithColumn("SentOn").AsDateTime().Nullable()

            // Audit Fields
            .WithColumn("CreatedByUserId").AsInt32().NotNullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime);


        // ========================
        // Foreign Keys
        // ========================

        Create.ForeignKey("FK_Survey_Request")
            .FromTable("Survey").ForeignColumn("RequestId")
            .ToTable("Request").PrimaryColumn("Id");

        Create.ForeignKey("FK_Survey_Formula")
            .FromTable("Survey").ForeignColumn("FormulaId")
            .ToTable("Formula").PrimaryColumn("Id");

        Create.ForeignKey("FK_Survey_User")
            .FromTable("Survey").ForeignColumn("CreatedByUserId")
            .ToTable("Users").PrimaryColumn("UserId");


        // ========================
        // Unique Constraints
        // ========================

        Create.UniqueConstraint("UQ_Survey_SurveyId")
            .OnTable("Survey")
            .Column("SurveyId");

        Create.UniqueConstraint("UQ_Survey_Token")
            .OnTable("Survey")
            .Column("SurveyUrlToken");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_Survey_Request").OnTable("Survey");
        Delete.ForeignKey("FK_Survey_Formula").OnTable("Survey");
        Delete.ForeignKey("FK_Survey_User").OnTable("Survey");

        Delete.Table("Survey");
    }

}