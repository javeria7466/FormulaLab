import { EntityDialog } from '@serenity-is/corelib';
import { IngredientForm, IngredientRow, IngredientService } from '../../ServerTypes/Ingredient';
import { IngredientStockEditor } from '../IngredientStock/IngredientStockEditor';
import { IngredientCodeMapEditor } from '../IngredientCodeMap/IngredientCodeMapEditor';
export class IngredientDialog extends EntityDialog<IngredientRow, any> {
    static override[Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getFormKey() { return IngredientForm.formKey; }
    protected override getRowDefinition() { return IngredientRow; }
    protected override getService() { return IngredientService.baseUrl; }

    protected form = new IngredientForm(this.idPrefix);

    private stockGrid: IngredientStockEditor;
    private codeMapGrid: IngredientCodeMapEditor;

    protected override afterLoadEntity() {
        super.afterLoadEntity();

        // For edit: filter by ingredient ID
        // For new: pass null so grids show ALL records
        var id = this.isNew() ? null : parseInt(this.entityId as string, 10);

       /* console.log(" DEBUG");
        console.log("entityId:", this.entityId, "parsed:", id);
        console.log("form.StockList:", this.form.StockList);
        console.log("form.CodeMapList:", this.form.CodeMapList);*/

        var stockGrid = this.form.StockList as any as IngredientStockEditor;
        if (stockGrid) {
            stockGrid.ingredientId = id;
            //console.log("Stock grid ingredientId set to:", id);
        }

        var codeMapGrid = this.form.CodeMapList as any as IngredientCodeMapEditor;
        if (codeMapGrid) {
            codeMapGrid.ingredientId = id;
            //console.log("CodeMap grid ingredientId set to:", id);
        }
    }
}