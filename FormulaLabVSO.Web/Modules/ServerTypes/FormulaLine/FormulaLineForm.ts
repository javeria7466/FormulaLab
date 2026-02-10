import { DecimalEditor, initFormType, IntegerEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface FormulaLineForm {
    FormulaLineId: StringEditor;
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

            var w0 = StringEditor;
            var w1 = ServiceLookupEditor;
            var w2 = DecimalEditor;
            var w3 = IntegerEditor;

            initFormType(FormulaLineForm, [
                'FormulaLineId', w0,
                'FormulaId', w1,
                'IngredientCodeMapId', w1,
                'QtyFor100ml', w2,
                'NoteType', w0,
                'LineOrder', w3
            ]);
        }
    }
}