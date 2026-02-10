import { EntityDialog } from '@serenity-is/corelib';
import { SurveyForm, SurveyRow, SurveyService } from '../../ServerTypes/Survey';

export class SurveyDialog extends EntityDialog<SurveyRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Survey.");

    protected override getFormKey() { return SurveyForm.formKey; }
    protected override getRowDefinition() { return SurveyRow; }
    protected override getService() { return SurveyService.baseUrl; }

    protected form = new SurveyForm(this.idPrefix);
}