import { fieldsProxy } from "@serenity-is/corelib";

export interface SurveyRow {
    Id?: number;
    SurveyId?: string;
    RequestId?: number;
    FormulaId?: number;
    SurveyUrlToken?: string;
    NotesToDisclose?: string;
    Status?: string;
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
    static readonly deletePermission = 'Survey:General';
    static readonly insertPermission = 'Survey:General';
    static readonly readPermission = 'Survey:General';
    static readonly updatePermission = 'Survey:General';

    static readonly Fields = fieldsProxy<SurveyRow>();
}