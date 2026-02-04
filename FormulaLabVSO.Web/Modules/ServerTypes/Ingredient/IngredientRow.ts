import { fieldsProxy } from '@serenity-is/corelib';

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
    static readonly localTextPrefix = 'Ingredient.Ingredient';

    static readonly deletePermission = 'Ingredient:General';
    static readonly insertPermission = 'Ingredient:General';
    static readonly readPermission = 'Ingredient:General';
    static readonly updatePermission = 'Ingredient:General';

    static readonly Fields = fieldsProxy<IngredientRow>();
}