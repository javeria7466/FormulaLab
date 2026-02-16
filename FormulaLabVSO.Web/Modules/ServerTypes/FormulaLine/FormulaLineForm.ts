import { DecimalEditor, initFormType, IntegerEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface FormulaLineForm {
    FormulaId: ServiceLookupEditor;
    IngredientCodeMapId: ServiceLookupEditor;
    QtyFor100ml: DecimalEditor;
    NoteType: StringEditor;
    LineOrder: IntegerEditor;
}

export class FormulaLineForm extends PrefixedContext {
    static readonly formKey = 'FormulaLine.FormulaLine';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!FormulaLineForm.init) {
            FormulaLineForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = DecimalEditor;
            var w2 = StringEditor;
            var w3 = IntegerEditor;

            initFormType(FormulaLineForm, [
                'FormulaId', w0,
                'IngredientCodeMapId', w0,
                'QtyFor100ml', w1,
                'NoteType', w2,
                'LineOrder', w3
            ]);
        }
    }
}