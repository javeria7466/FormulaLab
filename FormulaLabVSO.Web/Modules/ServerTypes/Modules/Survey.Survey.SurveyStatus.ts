import { registerEnum } from "@serenity-is/corelib";

export enum SurveyStatus {
    Created = 1,
    Sent = 5,
    Completed = 10
}
registerEnum(SurveyStatus, 'FormulaLabVSO.Modules.Survey.Survey.SurveyStatus');