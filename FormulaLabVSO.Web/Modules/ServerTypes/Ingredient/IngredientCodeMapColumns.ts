import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { IngredientCodeMapRow } from "./IngredientCodeMapRow";

export interface IngredientCodeMapColumns {
    CodeMapId: Column<IngredientCodeMapRow>;
    IngredientCode: Column<IngredientCodeMapRow>;
    IngredientName: Column<IngredientCodeMapRow>;
    IsActive: Column<IngredientCodeMapRow>;
    CreatedOn: Column<IngredientCodeMapRow>;
}

export class IngredientCodeMapColumns extends ColumnsBase<IngredientCodeMapRow> {
    static readonly columnsKey = 'Ingredient.IngredientCodeMap';
    static readonly Fields = fieldsProxy<IngredientCodeMapColumns>();
}