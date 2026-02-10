import { fieldsProxy } from "@serenity-is/corelib";

export interface WorkOrderRow {
    Id?: number;
    WorkOrderId?: string;
    RequestId?: number;
    FormulaId?: number;
    RequestedVolumeMl?: number;
    AssignedToUserId?: number;
    Status?: string;
    CreatedOn?: string;
    RequestCustomerName?: string;
    FormulaName?: string;
    AssignedToUserUsername?: string;
}

export abstract class WorkOrderRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'Status';
    static readonly localTextPrefix = 'WorkOrder.WorkOrder';
    static readonly deletePermission = 'WorkOrder:General';
    static readonly insertPermission = 'WorkOrder:General';
    static readonly readPermission = 'WorkOrder:General';
    static readonly updatePermission = 'WorkOrder:General';

    static readonly Fields = fieldsProxy<WorkOrderRow>();
}