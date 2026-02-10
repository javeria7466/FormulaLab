import { DateEditor, DecimalEditor, initFormType, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface IngredientStockForm {
    IngredientId: ServiceLookupEditor;
    Barcode: StringEditor;
    Location: StringEditor;
    QtyOnHand: DecimalEditor;
    UoM: StringEditor;
    RealCostPerKg: DecimalEditor;
    InternalCostPerKg: DecimalEditor;
    ExpiryDate: DateEditor;
}

export class IngredientStockForm extends PrefixedContext {
    static readonly formKey = 'IngredientStock.IngredientStock';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!IngredientStockForm.init) {
            IngredientStockForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = StringEditor;
            var w2 = DecimalEditor;
            var w3 = DateEditor;

            initFormType(IngredientStockForm, [
                'IngredientId', w0,
                'Barcode', w1,
                'Location', w1,
                'QtyOnHand', w2,
                'UoM', w1,
                'RealCostPerKg', w2,
                'InternalCostPerKg', w2,
                'ExpiryDate', w3
            ]);
        }
    }
}