import { EntityGrid } from '@serenity-is/corelib';
import { FormulaLineColumns, FormulaLineRow, FormulaLineService } from '../../ServerTypes/FormulaLine';
import { FormulaLineDialog } from './FormulaLineDialog';

export class FormulaLineGrid extends EntityGrid<FormulaLineRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.FormulaLine.");

    protected override getColumnsKey() { return FormulaLineColumns.columnsKey; }
    protected override getDialogType() { return FormulaLineDialog; }
    protected override getRowDefinition() { return FormulaLineRow; }
    protected override getService() { return FormulaLineService.baseUrl; }
}