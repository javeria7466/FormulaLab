import { EntityDialog } from '@serenity-is/corelib';
import { IngredientForm, IngredientRow, IngredientService } from '../../ServerTypes/Ingredient';
import { IngredientStockEditor } from '../IngredientStock/IngredientStockEditor';

export class IngredientDialog extends EntityDialog<IngredientRow, any> {
    static override[Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getFormKey() { return IngredientForm.formKey; }
    protected override getRowDefinition() { return IngredientRow; }
    protected override getService() { return IngredientService.baseUrl; }

    protected form = new IngredientForm(this.idPrefix);

    private stockGrid: IngredientStockEditor;

    protected override afterLoadEntity() {
        super.afterLoadEntity();

        // Find the stock editor in the form and pass the current Ingredient's ID
        this.stockGrid = this.findById("StockList") as any;
        if (this.stockGrid) {
            this.stockGrid.ingredientId = this.entityId;
        }
    }
}