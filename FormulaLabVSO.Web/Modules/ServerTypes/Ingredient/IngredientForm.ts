import { PrefixedContext, IntegerEditor, StringEditor, BooleanEditor, DateEditor, initFormType } from '@serenity-is/corelib';

export interface IngredientForm {
    IngredientGuid: StringEditor;
    IngredientName: StringEditor;
    CasNumber: StringEditor;
    Family: StringEditor;
    SubFamily: StringEditor;
    Origin: StringEditor;
    SupplierName: StringEditor;
    IngredientType: StringEditor;
    IsActive: BooleanEditor;
    CreatedOn: DateEditor;
}

export class IngredientForm extends PrefixedContext {
    static readonly formKey = 'Ingredient.Ingredient';
    private static init: boolean;
    
    constructor(prefix: string) {
        super(prefix);
        if (!IngredientForm.init)  {
            IngredientForm.init = true;
            
            var w0 = IntegerEditor;
            var w1 = StringEditor;
            var w2 = BooleanEditor;
            var w3 = DateEditor;

            initFormType(IngredientForm, [
            'IngredientGuid', w1,
            'IngredientName', w1,
            'CasNumber', w1,
            'Family', w1,
            'SubFamily', w1,
            'Origin', w1,
            'SupplierName', w1,
            'IngredientType', w1,
            'IsActive', w2,
            'CreatedOn', w3,
            ]);
        }
    }
}