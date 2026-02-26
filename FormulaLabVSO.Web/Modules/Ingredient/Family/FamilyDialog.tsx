import { EntityDialog } from '@serenity-is/corelib';
import { FamilyForm, FamilyRow, FamilyService } from '../../ServerTypes/Ingredient';

export class FamilyDialog extends EntityDialog<FamilyRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getFormKey() { return FamilyForm.formKey; }
    protected override getRowDefinition() { return FamilyRow; }
    protected override getService() { return FamilyService.baseUrl; }

    protected form = new FamilyForm(this.idPrefix);
}