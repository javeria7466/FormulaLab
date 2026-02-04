import { EntityDialog } from '@serenity-is/corelib';
import { RequestForm, RequestRow, RequestService } from '../../ServerTypes/Request';

export class RequestDialog extends EntityDialog<RequestRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Request.");

    protected override getFormKey() { return RequestForm.formKey; }
    protected override getRowDefinition() { return RequestRow; }
    protected override getService() { return RequestService.baseUrl; }

    protected form = new RequestForm(this.idPrefix);
}