import { EntityGrid } from '@serenity-is/corelib';
import { WorkOrderLineColumns, WorkOrderLineRow, WorkOrderLineService } from '../../ServerTypes/WorkOrderLine';
import { WorkOrderLineDialog } from './WorkOrderLineDialog';

export class WorkOrderLineGrid extends EntityGrid<WorkOrderLineRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.WorkOrderLine.");

    protected override getColumnsKey() { return WorkOrderLineColumns.columnsKey; }
    protected override getDialogType() { return WorkOrderLineDialog; }
    protected override getRowDefinition() { return WorkOrderLineRow; }
    protected override getService() { return WorkOrderLineService.baseUrl; }
}