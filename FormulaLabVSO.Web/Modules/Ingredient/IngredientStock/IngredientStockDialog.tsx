import { EntityDialog } from '@serenity-is/corelib';
import { IngredientStockForm, IngredientStockRow, IngredientStockService } from '../../ServerTypes/Ingredient';

export class IngredientStockDialog extends EntityDialog<IngredientStockRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getFormKey() { return IngredientStockForm.formKey; }
    protected override getRowDefinition() { return IngredientStockRow; }
    protected override getService() { return IngredientStockService.baseUrl; }

    protected form = new IngredientStockForm(this.idPrefix);
}