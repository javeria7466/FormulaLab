import { EntityGrid } from '@serenity-is/corelib';
import { WorkOrderColumns, WorkOrderRow, WorkOrderService } from '../../ServerTypes/WorkOrder';
import { WorkOrderDialog } from './WorkOrderDialog';

export class WorkOrderGrid extends EntityGrid<WorkOrderRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.WorkOrder.");

    protected override getColumnsKey() { return WorkOrderColumns.columnsKey; }
    protected override getDialogType() { return WorkOrderDialog; }
    protected override getRowDefinition() { return WorkOrderRow; }
    protected override getService() { return WorkOrderService.baseUrl; }
}