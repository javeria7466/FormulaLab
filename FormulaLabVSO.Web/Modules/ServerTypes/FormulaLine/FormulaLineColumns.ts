import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { FormulaLineRow } from "./FormulaLineRow";

export interface FormulaLineColumns {
    Id: Column<FormulaLineRow>;
    FormulaLineId: Column<FormulaLineRow>;
    FormulaName: Column<FormulaLineRow>;
    IngredientCodeMapIngredientCode: Column<FormulaLineRow>;
    QtyFor100ml: Column<FormulaLineRow>;
    NoteType: Column<FormulaLineRow>;
    LineOrder: Column<FormulaLineRow>;
}

export class FormulaLineColumns extends ColumnsBase<FormulaLineRow> {
    static readonly columnsKey = 'FormulaLine.FormulaLine';
    static readonly Fields = fieldsProxy<FormulaLineColumns>();
}