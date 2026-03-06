import { BooleanEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";
import { IngredientCodeMapEditor } from "../../Ingredient/IngredientCodeMap/IngredientCodeMapEditor";
import { IngredientStockEditor } from "../../Ingredient/IngredientStock/IngredientStockEditor";

export interface IngredientForm {
    IngredientName: StringEditor;
    CasNumber: StringEditor;
    IngredientType: StringEditor;
    IsActive: BooleanEditor;
    FamilyId: LookupEditor;
    SubFamilyId: LookupEditor;
    Origin: StringEditor;
    SupplierName: StringEditor;
    CodeMapList: IngredientCodeMapEditor;
    StockList: IngredientStockEditor;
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
            var w2 = LookupEditor;
            var w3 = IngredientCodeMapEditor;
            var w4 = IngredientStockEditor;

            initFormType(IngredientForm, [
                'IngredientName', w0,
                'CasNumber', w0,
                'IngredientType', w0,
                'IsActive', w1,
                'FamilyId', w2,
                'SubFamilyId', w2,
                'Origin', w0,
                'SupplierName', w0,
                'CodeMapList', w3,
                'StockList', w4
            ]);
        }
    }
}