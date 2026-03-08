import { GridEditorBase, GridEditorDialog } from '@serenity-is/corelib';
import { FormulaLineColumns, FormulaLineForm, FormulaLineRow } from '../../ServerTypes/Formula';

export class FormulaLineEditor extends GridEditorBase<FormulaLineRow> {
    static override [Symbol.typeInfo] = this.registerEditor("FormulaLabVSO.Formula.FormulaLineEditor");

    protected override getColumnsKey() { return FormulaLineColumns.columnsKey; }
    protected override getDialogType() { return FormulaLineEditorDialog; }
    protected override getLocalTextPrefix() { return FormulaLineRow.localTextPrefix; }
}

export class FormulaLineEditorDialog extends GridEditorDialog<FormulaLineRow> {
    static override [Symbol.typeInfo] = this.registerClass("FormulaLabVSO.Formula.FormulaLineEditorDialog");

    protected override getFormKey() { return FormulaLineForm.formKey; }
    protected override getLocalTextPrefix() { return FormulaLineRow.localTextPrefix; }

    protected form = new FormulaLineForm(this.idPrefix);

    protected override afterLoadEntity() {
        super.afterLoadEntity();
        // Hide FormulaId — it's set automatically by the parent Formula
        this.form.FormulaId.domNode.closest('.field')?.classList.add('hidden');
    }
}
