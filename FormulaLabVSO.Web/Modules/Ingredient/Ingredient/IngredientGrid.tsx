import { EntityGrid } from '@serenity-is/corelib';
import { IngredientColumns, IngredientRow, IngredientService } from '../../ServerTypes/Ingredient';
import { IngredientDialog } from './IngredientDialog';

export class IngredientGrid extends EntityGrid<IngredientRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getColumnsKey() { return IngredientColumns.columnsKey; }
    protected override getDialogType() { return IngredientDialog; }
    protected override getRowDefinition() { return IngredientRow; }
    protected override getService() { return IngredientService.baseUrl; }
}