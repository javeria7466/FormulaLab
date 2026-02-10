import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { SurveyRow } from "./SurveyRow";

export interface SurveyColumns {
    Id: Column<SurveyRow>;
    SurveyId: Column<SurveyRow>;
    RequestCustomerName: Column<SurveyRow>;
    FormulaName: Column<SurveyRow>;
    SurveyUrlToken: Column<SurveyRow>;
    NotesToDisclose: Column<SurveyRow>;
    Status: Column<SurveyRow>;
    SentOn: Column<SurveyRow>;
    CreatedByUserUsername: Column<SurveyRow>;
    CreatedOn: Column<SurveyRow>;
}

export class SurveyColumns extends ColumnsBase<SurveyRow> {
    static readonly columnsKey = 'Survey.Survey';
    static readonly Fields = fieldsProxy<SurveyColumns>();
}