import { BooleanEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";
import { FamilyDialog } from "../../Ingredient/Family/FamilyDialog";

export interface SubFamilyForm {
    FamilyId: LookupEditor;
    SubFamilyName: StringEditor;
    IsActive: BooleanEditor;
}

export class SubFamilyForm extends PrefixedContext {
    static readonly formKey = 'Ingredient.SubFamily';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!SubFamilyForm.init) {
            SubFamilyForm.init = true;

            var w0 = LookupEditor;
            var w1 = StringEditor;
            var w2 = BooleanEditor;

            initFormType(SubFamilyForm, [
                'FamilyId', w0,
                'SubFamilyName', w1,
                'IsActive', w2
            ]);
        }
    }
}

queueMicrotask(() => [FamilyDialog]); // referenced dialogs