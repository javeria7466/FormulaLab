import { fieldsProxy } from "@serenity-is/corelib";

export interface FormulaLineRow {
    Id?: number;
    FormulaLineId?: string;
    FormulaId?: number;
    IngredientCodeMapId?: number;
    QtyFor100ml?: number;
    NoteType?: string;
    LineOrder?: number;
    FormulaName?: string;
    IngredientCodeMapIngredientCode?: string;
}

export abstract class FormulaLineRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'NoteType';
    static readonly localTextPrefix = 'FormulaLine.FormulaLine';
    static readonly deletePermission = 'FormulaLine:General';
    static readonly insertPermission = 'FormulaLine:General';
    static readonly readPermission = 'FormulaLine:General';
    static readonly updatePermission = 'FormulaLine:General';

    static readonly Fields = fieldsProxy<FormulaLineRow>();
}