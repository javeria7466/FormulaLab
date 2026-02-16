import { BooleanEditor, initFormType, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface IngredientForm {
    IngredientName: StringEditor;
    CasNumber: StringEditor;
    IngredientType: StringEditor;
    IsActive: BooleanEditor;
    Family: StringEditor;
    SubFamily: StringEditor;
    Origin: StringEditor;
    SupplierName: StringEditor;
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

            initFormType(IngredientForm, [
                'IngredientName', w0,
                'CasNumber', w0,
                'IngredientType', w0,
                'IsActive', w1,
                'Family', w0,
                'SubFamily', w0,
                'Origin', w0,
                'SupplierName', w0
            ]);
        }
    }
}