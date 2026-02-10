import { EntityGrid } from '@serenity-is/corelib';
import { NotificationColumns, NotificationRow, NotificationService } from '../../ServerTypes/Notification';
import { NotificationDialog } from './NotificationDialog';

export class NotificationGrid extends EntityGrid<NotificationRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Notification.");

    protected override getColumnsKey() { return NotificationColumns.columnsKey; }
    protected override getDialogType() { return NotificationDialog; }
    protected override getRowDefinition() { return NotificationRow; }
    protected override getService() { return NotificationService.baseUrl; }
}