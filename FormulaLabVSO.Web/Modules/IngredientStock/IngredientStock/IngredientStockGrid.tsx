import { EntityGrid } from '@serenity-is/corelib';
import { IngredientStockColumns, IngredientStockRow, IngredientStockService } from '../../ServerTypes/IngredientStock';
import { IngredientStockDialog } from './IngredientStockDialog';

export class IngredientStockGrid extends EntityGrid<IngredientStockRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.IngredientStock.");

    protected override getColumnsKey() { return IngredientStockColumns.columnsKey; }
    protected override getDialogType() { return IngredientStockDialog; }
    protected override getRowDefinition() { return IngredientStockRow; }
    protected override getService() { return IngredientStockService.baseUrl; }
}