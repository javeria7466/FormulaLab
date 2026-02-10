import { EntityDialog } from '@serenity-is/corelib';
import { FeedbackForm, FeedbackRow, FeedbackService } from '../../ServerTypes/Feedback';

export class FeedbackDialog extends EntityDialog<FeedbackRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Feedback.");

    protected override getFormKey() { return FeedbackForm.formKey; }
    protected override getRowDefinition() { return FeedbackRow; }
    protected override getService() { return FeedbackService.baseUrl; }

    protected form = new FeedbackForm(this.idPrefix);
}