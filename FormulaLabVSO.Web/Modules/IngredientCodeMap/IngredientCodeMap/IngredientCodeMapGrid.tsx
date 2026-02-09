import { EntityGrid } from '@serenity-is/corelib';
import { IngredientCodeMapColumns, IngredientCodeMapRow, IngredientCodeMapService } from '../../ServerTypes/IngredientCodeMap';
import { IngredientCodeMapDialog } from './IngredientCodeMapDialog';

export class IngredientCodeMapGrid extends EntityGrid<IngredientCodeMapRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.IngredientCodeMap.");

    protected override getColumnsKey() { return IngredientCodeMapColumns.columnsKey; }
    protected override getDialogType() { return IngredientCodeMapDialog; }
    protected override getRowDefinition() { return IngredientCodeMapRow; }
    protected override getService() { return IngredientCodeMapService.baseUrl; }
}