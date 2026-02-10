import { EntityDialog } from '@serenity-is/corelib';
import { FormulaForm, FormulaRow, FormulaService } from '../../ServerTypes/Formula';

export class FormulaDialog extends EntityDialog<FormulaRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Formula.");

    protected override getFormKey() { return FormulaForm.formKey; }
    protected override getRowDefinition() { return FormulaRow; }
    protected override getService() { return FormulaService.baseUrl; }

    protected form = new FormulaForm(this.idPrefix);
}