import { EntityGrid } from '@serenity-is/corelib';
import { SurveyColumns, SurveyRow, SurveyService } from '../../ServerTypes/Survey';
import { SurveyDialog } from './SurveyDialog';

export class SurveyGrid extends EntityGrid<SurveyRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Survey.");

    protected override getColumnsKey() { return SurveyColumns.columnsKey; }
    protected override getDialogType() { return SurveyDialog; }
    protected override getRowDefinition() { return SurveyRow; }
    protected override getService() { return SurveyService.baseUrl; }
}