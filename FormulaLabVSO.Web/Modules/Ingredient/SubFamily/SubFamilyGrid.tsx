import { EntityGrid } from '@serenity-is/corelib';
import { SubFamilyColumns, SubFamilyRow, SubFamilyService } from '../../ServerTypes/Ingredient';
import { SubFamilyDialog } from './SubFamilyDialog';

export class SubFamilyGrid extends EntityGrid<SubFamilyRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Ingredient.");

    protected override getColumnsKey() { return SubFamilyColumns.columnsKey; }
    protected override getDialogType() { return SubFamilyDialog; }
    protected override getRowDefinition() { return SubFamilyRow; }
    protected override getService() { return SubFamilyService.baseUrl; }
}