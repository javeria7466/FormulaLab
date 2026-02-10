import { fieldsProxy } from "@serenity-is/corelib";

export interface FormulaRow {
    Id?: number;
    FormulaId?: string;
    RequestId?: number;
    VersionNo?: number;
    FormulaName?: string;
    CreatedByUserId?: number;
    Status?: string;
    CreatedOn?: string;
    UpdatedOn?: string;
    CreatedByUserUsername?: string;
}

export abstract class FormulaRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'FormulaName';
    static readonly localTextPrefix = 'Formula.Formula';
    static readonly deletePermission = 'Formula:General';
    static readonly insertPermission = 'Formula:General';
    static readonly readPermission = 'Formula:General';
    static readonly updatePermission = 'Formula:General';

    static readonly Fields = fieldsProxy<FormulaRow>();
}