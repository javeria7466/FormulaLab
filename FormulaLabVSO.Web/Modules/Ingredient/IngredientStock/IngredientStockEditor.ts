import { EntityGrid } from '@serenity-is/corelib';
import { IngredientStockColumns, IngredientStockRow, IngredientStockService } from '../../ServerTypes/Ingredient';
import { IngredientStockEditDialog } from './IngredientStockEditDialog';

export class IngredientStockEditor extends EntityGrid<IngredientStockRow> {
    static override[Symbol.typeInfo] = this.registerEditor("FormulaLabVSO.Ingredient.IngredientStockEditor");

    private _ingredientId: number;

    protected override getColumnsKey() { return IngredientStockColumns.columnsKey; }
    protected override getDialogType() { return IngredientStockEditDialog; }
    protected override getRowDefinition() { return IngredientStockRow; }
    protected override getService() { return IngredientStockService.baseUrl; }

    get ingredientId() {
        return this._ingredientId;
    }

    set ingredientId(value: number) {
        if (this._ingredientId !== value) {
            this._ingredientId = value;
            this.refresh();
        }
    }

    protected override getInitialTitle() {
        return null;
    }

    protected override onViewSubmit() {
        if (!super.onViewSubmit()) return false;
        // Don't load anything if no ingredientId is set
       // if (!this._ingredientId) {
         //   return false;
        //}

        var request = this.view.params as any;
        request.EqualityFilter = request.EqualityFilter || {};

        // If ingredientId is set, filter by it
        // If null (new record), show ALL records
        if (this._ingredientId) {
            request.EqualityFilter["IngredientId"] = this._ingredientId;
        }


        return true;
    }

    protected override addButtonClick() {
        this.editItem({ IngredientId: this._ingredientId } as any);
    }
}