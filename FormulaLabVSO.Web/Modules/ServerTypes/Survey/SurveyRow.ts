import { fieldsProxy } from "@serenity-is/corelib";
import { SurveyStatus } from "../Modules/Survey.Survey.SurveyStatus";

export interface SurveyRow {
    Id?: number;
    SurveyId?: string;
    RequestId?: number;
    FormulaId?: number;
    SurveyUrlToken?: string;
    NotesToDisclose?: string;
    Status?: SurveyStatus;
    SentOn?: string;
    CreatedByUserId?: number;
    CreatedOn?: string;
    RequestCustomerName?: string;
    FormulaName?: string;
    CreatedByUserUsername?: string;
}

export abstract class SurveyRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'SurveyUrlToken';
    static readonly localTextPrefix = 'Survey.Survey';
    static readonly deletePermission = 'Survey';
    static readonly insertPermission = 'Survey';
    static readonly readPermission = 'Survey';
    static readonly updatePermission = 'Survey';

    static readonly Fields = fieldsProxy<SurveyRow>();
}