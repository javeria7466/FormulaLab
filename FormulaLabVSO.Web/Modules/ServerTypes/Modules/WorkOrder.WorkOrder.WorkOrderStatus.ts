import { registerEnum } from "@serenity-is/corelib";

export enum WorkOrderStatus {
    Draft = 10,
    Assigned = 20,
    InProgress = 30,
    Completed = 40,
    Cancelled = 50
}
registerEnum(WorkOrderStatus, 'FormulaLabVSO.Modules.WorkOrder.WorkOrder.WorkOrderStatus', 'WorkOrder.WorkOrderStatus');