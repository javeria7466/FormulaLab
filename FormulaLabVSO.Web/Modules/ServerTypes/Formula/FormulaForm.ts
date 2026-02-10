import { initFormType, IntegerEditor, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface FormulaForm {
    FormulaId: StringEditor;
    RequestId: IntegerEditor;
    VersionNo: IntegerEditor;
    FormulaName: StringEditor;
    CreatedByUserId: LookupEditor;
    Status: StringEditor;
}

export class FormulaForm extends PrefixedContext {
    static readonly formKey = 'Formula.Formula';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!FormulaForm.init) {
            FormulaForm.init = true;

            var w0 = StringEditor;
            var w1 = IntegerEditor;
            var w2 = LookupEditor;

            initFormType(FormulaForm, [
                'FormulaId', w0,
                'RequestId', w1,
                'VersionNo', w1,
                'FormulaName', w0,
                'CreatedByUserId', w2,
                'Status', w0
            ]);
        }
    }
}