import { EntityDialog } from '@serenity-is/corelib';
import { WorkOrderLineForm, WorkOrderLineRow, WorkOrderLineService } from '../../ServerTypes/WorkOrderLine';

export class WorkOrderLineDialog extends EntityDialog<WorkOrderLineRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.WorkOrderLine.");

    protected override getFormKey() { return WorkOrderLineForm.formKey; }
    protected override getRowDefinition() { return WorkOrderLineRow; }
    protected override getService() { return WorkOrderLineService.baseUrl; }

    protected form = new WorkOrderLineForm(this.idPrefix);
}