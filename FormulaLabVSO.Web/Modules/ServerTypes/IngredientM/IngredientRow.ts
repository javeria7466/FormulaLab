import { fieldsProxy } from "@serenity-is/corelib";

export interface IngredientRow {
    IngredientIntId?: number;
    IngredientGuid?: string;
    IngredientName?: string;
    CasNumber?: string;
    Family?: string;
    SubFamily?: string;
    Origin?: string;
    SupplierName?: string;
    IngredientType?: string;
    IsActive?: boolean;
    CreatedOn?: string;
}

export abstract class IngredientRow {
    static readonly idProperty = 'IngredientIntId';
    static readonly nameProperty = 'IngredientName';
    static readonly localTextPrefix = 'IngredientM.Ingredient';
    static readonly deletePermission = 'IngredientM:General';
    static readonly insertPermission = 'IngredientM:General';
    static readonly readPermission = 'IngredientM:General';
    static readonly updatePermission = 'IngredientM:General';

    static readonly Fields = fieldsProxy<IngredientRow>();
}