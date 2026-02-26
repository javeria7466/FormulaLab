import { EntityDialog } from '@serenity-is/corelib';
import { SubFamilyForm, SubFamilyRow, SubFamilyService } from '../../ServerTypes/Ingredient';

export class SubFamilyDialog extends EntityDialog<SubFamilyRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getFormKey() { return SubFamilyForm.formKey; }
    protected override getRowDefinition() { return SubFamilyRow; }
    protected override getService() { return SubFamilyService.baseUrl; }

    protected form = new SubFamilyForm(this.idPrefix);
}