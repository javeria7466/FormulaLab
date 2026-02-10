import { BooleanEditor, initFormType, PrefixedContext, ServiceLookupEditor } from "@serenity-is/corelib";

export interface IngredientCodeMapForm {
    IngredientId: ServiceLookupEditor;
    IsActive: BooleanEditor;
}

export class IngredientCodeMapForm extends PrefixedContext {
    static readonly formKey = 'IngredientCodeMap.IngredientCodeMap';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!IngredientCodeMapForm.init) {
            IngredientCodeMapForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = BooleanEditor;

            initFormType(IngredientCodeMapForm, [
                'IngredientId', w0,
                'IsActive', w1
            ]);
        }
    }
}