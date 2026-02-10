import { EntityDialog } from '@serenity-is/corelib';
import { NotificationForm, NotificationRow, NotificationService } from '../../ServerTypes/Notification';

export class NotificationDialog extends EntityDialog<NotificationRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Notification.");

    protected override getFormKey() { return NotificationForm.formKey; }
    protected override getRowDefinition() { return NotificationRow; }
    protected override getService() { return NotificationService.baseUrl; }

    protected form = new NotificationForm(this.idPrefix);
}