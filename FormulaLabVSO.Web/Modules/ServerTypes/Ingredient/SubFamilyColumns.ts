import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { SubFamilyRow } from "./SubFamilyRow";

export interface SubFamilyColumns {
    Id: Column<SubFamilyRow>;
    SubFamilyId: Column<SubFamilyRow>;
    FamilyName: Column<SubFamilyRow>;
    SubFamilyName: Column<SubFamilyRow>;
    IsActive: Column<SubFamilyRow>;
    CreatedOn: Column<SubFamilyRow>;
}

export class SubFamilyColumns extends ColumnsBase<SubFamilyRow> {
    static readonly columnsKey = 'Ingredient.SubFamily';
    static readonly Fields = fieldsProxy<SubFamilyColumns>();
}