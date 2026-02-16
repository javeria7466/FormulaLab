import { initFormType, IntegerEditor, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface FormulaForm {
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

            var w0 = IntegerEditor;
            var w1 = StringEditor;
            var w2 = LookupEditor;

            initFormType(FormulaForm, [
                'RequestId', w0,
                'VersionNo', w0,
                'FormulaName', w1,
                'CreatedByUserId', w2,
                'Status', w1
            ]);
        }
    }
}