import { fieldsProxy } from "@serenity-is/corelib";

export interface IngredientRow {
    Id?: number;
    IngredientId?: string;
    IngredientName?: string;
    CasNumber?: string;
    Family?: string;
    SubFamily?: string;
    Origin?: string;
    SupplierName?: string;
    IngredientType?: string;
    IsActive?: boolean;
    CreatedOn?: string;
    CreatedByUserId?: number;
    CreatedByUserDisplayName?: string;
}

export abstract class IngredientRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'IngredientName';
    static readonly localTextPrefix = 'Ingredient.Ingredient';
    static readonly deletePermission = 'Ingredient:General';
    static readonly insertPermission = 'Ingredient:General';
    static readonly readPermission = 'Ingredient:General';
    static readonly updatePermission = 'Ingredient:General';

    static readonly Fields = fieldsProxy<IngredientRow>();
}