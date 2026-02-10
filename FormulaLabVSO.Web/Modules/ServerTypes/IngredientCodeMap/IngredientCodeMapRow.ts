import { fieldsProxy } from "@serenity-is/corelib";

export interface IngredientCodeMapRow {
    CodeMapId?: number;
    IngredientCode?: string;
    IngredientId?: number;
    IsActive?: boolean;
    CreatedOn?: string;
    IngredientName?: string;
}

export abstract class IngredientCodeMapRow {
    static readonly idProperty = 'CodeMapId';
    static readonly nameProperty = 'IngredientCode';
    static readonly localTextPrefix = 'IngredientCodeMap.IngredientCodeMap';
    static readonly deletePermission = 'IngredientCodeMap:General';
    static readonly insertPermission = 'IngredientCodeMap:General';
    static readonly readPermission = 'IngredientCodeMap:General';
    static readonly updatePermission = 'IngredientCodeMap:General';

    static readonly Fields = fieldsProxy<IngredientCodeMapRow>();
}