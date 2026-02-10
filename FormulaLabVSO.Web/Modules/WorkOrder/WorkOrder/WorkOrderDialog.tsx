import { EntityDialog } from '@serenity-is/corelib';
import { WorkOrderForm, WorkOrderRow, WorkOrderService } from '../../ServerTypes/WorkOrder';

export class WorkOrderDialog extends EntityDialog<WorkOrderRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.WorkOrder.");

    protected override getFormKey() { return WorkOrderForm.formKey; }
    protected override getRowDefinition() { return WorkOrderRow; }
    protected override getService() { return WorkOrderService.baseUrl; }

    protected form = new WorkOrderForm(this.idPrefix);
}