import { EntityDialog } from '@serenity-is/corelib';
import { FormulaLineForm, FormulaLineRow, FormulaLineService } from '../../ServerTypes/FormulaLine';

export class FormulaLineDialog extends EntityDialog<FormulaLineRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.FormulaLine.");

    protected override getFormKey() { return FormulaLineForm.formKey; }
    protected override getRowDefinition() { return FormulaLineRow; }
    protected override getService() { return FormulaLineService.baseUrl; }

    protected form = new FormulaLineForm(this.idPrefix);
}