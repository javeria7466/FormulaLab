import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { FormulaStatus } from "../Modules/Formula.Formula.FormulaStatus";
import { FormulaRow } from "./FormulaRow";

export interface FormulaColumns {
    Id: Column<FormulaRow>;
    FormulaId: Column<FormulaRow>;
    RequestCustomerName: Column<FormulaRow>;
    VersionNo: Column<FormulaRow>;
    FormulaName: Column<FormulaRow>;
    CreatedByUserUsername: Column<FormulaRow>;
    Status: Column<FormulaRow>;
    CreatedOn: Column<FormulaRow>;
    UpdatedOn: Column<FormulaRow>;
}

export class FormulaColumns extends ColumnsBase<FormulaRow> {
    static readonly columnsKey = 'Formula.Formula';
    static readonly Fields = fieldsProxy<FormulaColumns>();
}

[FormulaStatus]; // referenced types