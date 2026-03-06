import { fieldsProxy } from "@serenity-is/corelib";
import { IngredientCodeMapRow } from "./IngredientCodeMapRow";
import { IngredientStockRow } from "./IngredientStockRow";

export interface IngredientRow {
    Id?: number;
    IngredientId?: string;
    IngredientName?: string;
    CasNumber?: string;
    FamilyId?: number;
    SubFamilyId?: number;
    Origin?: string;
    SupplierName?: string;
    IngredientType?: string;
    IsActive?: boolean;
    CreatedOn?: string;
    CreatedByUserId?: number;
    FamilyName?: string;
    SubFamilyName?: string;
    CreatedByUserUsername?: string;
    StockList?: IngredientStockRow[];
    CodeMapList?: IngredientCodeMapRow[];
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