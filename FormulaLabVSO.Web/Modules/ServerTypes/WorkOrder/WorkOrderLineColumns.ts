import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { WorkOrderLineRow } from "./WorkOrderLineRow";

export interface WorkOrderLineColumns {
    Id: Column<WorkOrderLineRow>;
    WorkOrderLineId: Column<WorkOrderLineRow>;
    WorkOrderId: Column<WorkOrderLineRow>;
    FormulaLineNoteType: Column<WorkOrderLineRow>;
    IngredientCodeMapIngredientCode: Column<WorkOrderLineRow>;
    QtyMlScaled: Column<WorkOrderLineRow>;
    StockIdUsed: Column<WorkOrderLineRow>;
    PouredByUserUsername: Column<WorkOrderLineRow>;
    PouredOn: Column<WorkOrderLineRow>;
    WorkOrderStatus: Column<WorkOrderLineRow>;
}

export class WorkOrderLineColumns extends ColumnsBase<WorkOrderLineRow> {
    static readonly columnsKey = 'WorkOrder.WorkOrderLine';
    static readonly Fields = fieldsProxy<WorkOrderLineColumns>();
}