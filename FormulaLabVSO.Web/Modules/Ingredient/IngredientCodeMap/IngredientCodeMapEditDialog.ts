import { EntityDialog } from '@serenity-is/corelib';
import { IngredientCodeMapForm, IngredientCodeMapRow, IngredientCodeMapService } from '../../ServerTypes/Ingredient';

export class IngredientCodeMapEditDialog extends EntityDialog<IngredientCodeMapRow, any> {
    static override[Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.IngredientCodeMapEditDialog");

    protected override getFormKey() { return IngredientCodeMapForm.formKey; }
    protected override getRowDefinition() { return IngredientCodeMapRow; }
    protected override getService() { return IngredientCodeMapService.baseUrl; }

    protected form = new IngredientCodeMapForm(this.idPrefix);
}