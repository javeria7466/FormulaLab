import { EnumEditor, initFormType, IntegerEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";
import { FormulaLineEditor } from "../../Formula/FormulaLine/FormulaLineEditor";
import { FormulaStatus } from "../Modules/Formula.Formula.FormulaStatus";

export interface FormulaForm {
    RequestId: ServiceLookupEditor;
    VersionNo: IntegerEditor;
    FormulaName: StringEditor;
    Status: EnumEditor;
    LineList: FormulaLineEditor;
}

export class FormulaForm extends PrefixedContext {
    static readonly formKey = 'Formula.Formula';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!FormulaForm.init) {
            FormulaForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = IntegerEditor;
            var w2 = StringEditor;
            var w3 = EnumEditor;
            var w4 = FormulaLineEditor;

            initFormType(FormulaForm, [
                'RequestId', w0,
                'VersionNo', w1,
                'FormulaName', w2,
                'Status', w3,
                'LineList', w4
            ]);
        }
    }
}

[FormulaStatus]; // referenced types