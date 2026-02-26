using FluentMigrator;

namespace FormulaLabVSO.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20260224_2000)]
public class DefaultDB_20260224_2000_StatusToInt : Migration
{
    public override void Up()
    {
        // Request
        Alter.Table("Request")
            .AlterColumn("Status")
            .AsInt32()
            .NotNullable()
            .WithDefaultValue(1);

      

        // Formula
        Alter.Table("Formula")
            .AlterColumn("Status")
            .AsInt32()
            .NotNullable()
            .WithDefaultValue(1);

        // Survey
        Alter.Table("Survey")
            .AlterColumn("Status")
            .AsInt32()
            .NotNullable()
            .WithDefaultValue(1);

    }

    public override void Down()
    {
        // optional rollback
    }
}