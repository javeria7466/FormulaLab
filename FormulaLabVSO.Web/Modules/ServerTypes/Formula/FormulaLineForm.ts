import { DecimalEditor, initFormType, IntegerEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface FormulaLineForm {
    FormulaId: ServiceLookupEditor;
    IngredientCodeMapId: ServiceLookupEditor;
    QtyFor100ml: DecimalEditor;
    LineOrder: IntegerEditor;
    NoteType: StringEditor;
}

export class FormulaLineForm extends PrefixedContext {
    static readonly formKey = 'Formula.FormulaLine';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!FormulaLineForm.init) {
            FormulaLineForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = DecimalEditor;
            var w2 = IntegerEditor;
            var w3 = StringEditor;

            initFormType(FormulaLineForm, [
                'FormulaId', w0,
                'IngredientCodeMapId', w0,
                'QtyFor100ml', w1,
                'LineOrder', w2,
                'NoteType', w3
            ]);
        }
    }
}