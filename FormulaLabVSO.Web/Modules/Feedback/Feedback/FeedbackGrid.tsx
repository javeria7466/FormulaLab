import { EntityGrid } from '@serenity-is/corelib';
import { FeedbackColumns, FeedbackRow, FeedbackService } from '../../ServerTypes/Feedback';
import { FeedbackDialog } from './FeedbackDialog';

export class FeedbackGrid extends EntityGrid<FeedbackRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Feedback.");

    protected override getColumnsKey() { return FeedbackColumns.columnsKey; }
    protected override getDialogType() { return FeedbackDialog; }
    protected override getRowDefinition() { return FeedbackRow; }
    protected override getService() { return FeedbackService.baseUrl; }
}