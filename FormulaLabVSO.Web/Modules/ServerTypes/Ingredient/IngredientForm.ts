import { BooleanEditor, initFormType, IntegerEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface IngredientForm {
    IngredientName: StringEditor;
    CasNumber: StringEditor;
    Family: StringEditor;
    SubFamily: StringEditor;
    Origin: StringEditor;
    SupplierName: StringEditor;
    IngredientType: StringEditor;
    IsActive: BooleanEditor;
    CreatedByUserId: IntegerEditor;
}

export class IngredientForm extends PrefixedContext {
    static readonly formKey = 'Ingredient.Ingredient';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!IngredientForm.init) {
            IngredientForm.init = true;

            var w0 = StringEditor;
            var w1 = BooleanEditor;
            var w2 = IntegerEditor;

            initFormType(IngredientForm, [
                'IngredientName', w0,
                'CasNumber', w0,
                'Family', w0,
                'SubFamily', w0,
                'Origin', w0,
                'SupplierName', w0,
                'IngredientType', w0,
                'IsActive', w1,
                'CreatedByUserId', w2
            ]);
        }
    }
}