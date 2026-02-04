import { EntityGrid } from '@serenity-is/corelib';
import { RequestColumns, RequestRow, RequestService } from '../../ServerTypes/Request';
import { RequestDialog } from './RequestDialog';

export class RequestGrid extends EntityGrid<RequestRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Request.");

    protected override getColumnsKey() { return RequestColumns.columnsKey; }
    protected override getDialogType() { return RequestDialog; }
    protected override getRowDefinition() { return RequestRow; }
    protected override getService() { return RequestService.baseUrl; }
}