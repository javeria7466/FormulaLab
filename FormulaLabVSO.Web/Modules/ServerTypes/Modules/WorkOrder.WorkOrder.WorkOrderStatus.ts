import { registerEnum } from "@serenity-is/corelib";

export enum WorkOrderStatus {
    Created = 1,
    InProgress = 5,
    ApproSampleReadyved = 15
}
registerEnum(WorkOrderStatus, 'FormulaLabVSO.Modules.WorkOrder.WorkOrder.WorkOrderStatus');