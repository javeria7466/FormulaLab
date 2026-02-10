using FluentMigrator;
using System;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260210_1700)]
public class DefaultDB_20260210_1700_CreateFeedbackTable : Migration
{
    public override void Up()
    {
        Create.Table("Feedback")
            .WithColumn("Id").AsInt32().PrimaryKey().Identity()

            // public GUID
            .WithColumn("FeedbackId").AsGuid().NotNullable()
                .WithDefault(SystemMethods.NewGuid)

            .WithColumn("SurveyId").AsInt32().Nullable()
            .WithColumn("RequestId").AsInt32().NotNullable()

            .WithColumn("SubmittedBy").AsString(200).Nullable()
            .WithColumn("FeedbackType").AsString(10).NotNullable()
                .WithDefaultValue("Text")

            .WithColumn("FeedbackText").AsString(int.MaxValue).Nullable()
            .WithColumn("AudioUrl").AsString(500).Nullable()
            .WithColumn("Rating").AsInt32().Nullable()

            .WithColumn("SubmittedOn").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime);

        // FKs
        Create.ForeignKey("FK_Feedback_Request")
            .FromTable("Feedback").ForeignColumn("RequestId")
            .ToTable("Request").PrimaryColumn("Id");

        Create.ForeignKey("FK_Feedback_Survey")
            .FromTable("Feedback").ForeignColumn("SurveyId")
            .ToTable("Survey").PrimaryColumn("Id");

        // unique guid
        Create.UniqueConstraint("UQ_Feedback_FeedbackId")
            .OnTable("Feedback")
            .Column("FeedbackId");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_Feedback_Request").OnTable("Feedback");
        Delete.ForeignKey("FK_Feedback_Survey").OnTable("Feedback");
        Delete.Table("Feedback");
    }
}
