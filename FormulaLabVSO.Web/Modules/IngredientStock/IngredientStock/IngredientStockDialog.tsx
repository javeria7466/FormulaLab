import { EntityDialog } from '@serenity-is/corelib';
import { IngredientStockForm, IngredientStockRow, IngredientStockService } from '../../ServerTypes/IngredientStock';

export class IngredientStockDialog extends EntityDialog<IngredientStockRow, any> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.IngredientStock.");

    protected override getFormKey() { return IngredientStockForm.formKey; }
    protected override getRowDefinition() { return IngredientStockRow; }
    protected override getService() { return IngredientStockService.baseUrl; }

    protected form = new IngredientStockForm(this.idPrefix);
}