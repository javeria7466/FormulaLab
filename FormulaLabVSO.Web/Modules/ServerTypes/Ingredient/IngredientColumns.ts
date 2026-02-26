import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { IngredientRow } from "./IngredientRow";

export interface IngredientColumns {
    Id: Column<IngredientRow>;
    IngredientId: Column<IngredientRow>;
    IngredientName: Column<IngredientRow>;
    CasNumber: Column<IngredientRow>;
    FamilyName: Column<IngredientRow>;
    SubFamilyName: Column<IngredientRow>;
    Origin: Column<IngredientRow>;
    SupplierName: Column<IngredientRow>;
    IngredientType: Column<IngredientRow>;
    IsActive: Column<IngredientRow>;
    CreatedOn: Column<IngredientRow>;
    CreatedByUserUsername: Column<IngredientRow>;
}

export class IngredientColumns extends ColumnsBase<IngredientRow> {
    static readonly columnsKey = 'Ingredient.Ingredient';
    static readonly Fields = fieldsProxy<IngredientColumns>();
}