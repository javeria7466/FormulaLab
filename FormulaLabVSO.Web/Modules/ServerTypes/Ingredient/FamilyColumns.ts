import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { FamilyRow } from "./FamilyRow";

export interface FamilyColumns {
    Id: Column<FamilyRow>;
    FamilyId: Column<FamilyRow>;
    FamilyName: Column<FamilyRow>;
    IsActive: Column<FamilyRow>;
    CreatedOn: Column<FamilyRow>;
}

export class FamilyColumns extends ColumnsBase<FamilyRow> {
    static readonly columnsKey = 'Ingredient.Family';
    static readonly Fields = fieldsProxy<FamilyColumns>();
}