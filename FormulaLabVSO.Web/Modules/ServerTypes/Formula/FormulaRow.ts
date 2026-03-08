import { fieldsProxy } from "@serenity-is/corelib";
import { FormulaStatus } from "../Modules/Formula.Formula.FormulaStatus";
import { FormulaLineRow } from "./FormulaLineRow";

export interface FormulaRow {
    Id?: number;
    FormulaId?: string;
    RequestId?: number;
    VersionNo?: number;
    FormulaName?: string;
    CreatedByUserId?: number;
    Status?: FormulaStatus;
    CreatedOn?: string;
    UpdatedOn?: string;
    RequestCustomerName?: string;
    CreatedByUserUsername?: string;
    LineList?: FormulaLineRow[];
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