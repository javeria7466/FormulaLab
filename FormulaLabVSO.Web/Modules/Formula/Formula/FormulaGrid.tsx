import { EntityGrid } from '@serenity-is/corelib';
import { FormulaColumns, FormulaRow, FormulaService } from '../../ServerTypes/Formula';
import { FormulaDialog } from './FormulaDialog';

export class FormulaGrid extends EntityGrid<FormulaRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Formula.");

    protected override getColumnsKey() { return FormulaColumns.columnsKey; }
    protected override getDialogType() { return FormulaDialog; }
    protected override getRowDefinition() { return FormulaRow; }
    protected override getService() { return FormulaService.baseUrl; }
}