import { fieldsProxy } from "@serenity-is/corelib";

export interface WorkOrderLineRow {
    Id?: number;
    WorkOrderLineId?: string;
    WorkOrderId?: number;
    FormulaLineId?: number;
    IngredientCodeMapId?: number;
    QtyMlScaled?: number;
    StockIdUsed?: string;
    PouredByUserId?: number;
    PouredOn?: string;
    WorkOrderStatus?: string;
    WorkOrderStatus1?: string;
    FormulaLineNoteType?: string;
    IngredientCodeMapIngredientCode?: string;
    PouredByUserUsername?: string;
}

export abstract class WorkOrderLineRow {
    static readonly idProperty = 'Id';
    static readonly nameProperty = 'StockIdUsed';
    static readonly localTextPrefix = 'WorkOrderLine.WorkOrderLine';
    static readonly deletePermission = 'WorkOrderLine:General';
    static readonly insertPermission = 'WorkOrderLine:General';
    static readonly readPermission = 'WorkOrderLine:General';
    static readonly updatePermission = 'WorkOrderLine:General';

    static readonly Fields = fieldsProxy<WorkOrderLineRow>();
}