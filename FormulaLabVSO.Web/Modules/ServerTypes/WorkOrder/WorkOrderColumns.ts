import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { WorkOrderRow } from "./WorkOrderRow";

export interface WorkOrderColumns {
    Id: Column<WorkOrderRow>;
    WorkOrderId: Column<WorkOrderRow>;
    RequestCustomerName: Column<WorkOrderRow>;
    FormulaName: Column<WorkOrderRow>;
    RequestedVolumeMl: Column<WorkOrderRow>;
    AssignedToUserUsername: Column<WorkOrderRow>;
    Status: Column<WorkOrderRow>;
    CreatedOn: Column<WorkOrderRow>;
}

export class WorkOrderColumns extends ColumnsBase<WorkOrderRow> {
    static readonly columnsKey = 'WorkOrder.WorkOrder';
    static readonly Fields = fieldsProxy<WorkOrderColumns>();
}