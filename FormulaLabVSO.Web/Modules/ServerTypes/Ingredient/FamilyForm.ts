import { BooleanEditor, initFormType, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface FamilyForm {
    FamilyName: StringEditor;
    IsActive: BooleanEditor;
}

export class FamilyForm extends PrefixedContext {
    static readonly formKey = 'Ingredient.Family';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!FamilyForm.init) {
            FamilyForm.init = true;

            var w0 = StringEditor;
            var w1 = BooleanEditor;

            initFormType(FamilyForm, [
                'FamilyName', w0,
                'IsActive', w1
            ]);
        }
    }
}