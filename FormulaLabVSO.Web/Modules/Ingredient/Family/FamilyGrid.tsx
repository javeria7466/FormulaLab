import { EntityGrid } from '@serenity-is/corelib';
import { FamilyColumns, FamilyRow, FamilyService } from '../../ServerTypes/Ingredient';
import { FamilyDialog } from './FamilyDialog';

export class FamilyGrid extends EntityGrid<FamilyRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getColumnsKey() { return FamilyColumns.columnsKey; }
    protected override getDialogType() { return FamilyDialog; }
    protected override getRowDefinition() { return FamilyRow; }
    protected override getService() { return FamilyService.baseUrl; }
}