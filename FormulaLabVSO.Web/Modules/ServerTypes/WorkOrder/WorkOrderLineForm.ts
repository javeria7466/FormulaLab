import { DateEditor, DecimalEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface WorkOrderLineForm {
    WorkOrderId: LookupEditor;
    FormulaLineId: LookupEditor;
    IngredientCodeMapId: LookupEditor;
    QtyMlScaled: DecimalEditor;
    StockIdUsed: StringEditor;
    PouredByUserId: LookupEditor;
    PouredOn: DateEditor;
    WorkOrderStatus: StringEditor;
}

export class WorkOrderLineForm extends PrefixedContext {
    static readonly formKey = 'WorkOrder.WorkOrderLine';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!WorkOrderLineForm.init) {
            WorkOrderLineForm.init = true;

            var w0 = LookupEditor;
            var w1 = DecimalEditor;
            var w2 = StringEditor;
            var w3 = DateEditor;

            initFormType(WorkOrderLineForm, [
                'WorkOrderId', w0,
                'FormulaLineId', w0,
                'IngredientCodeMapId', w0,
                'QtyMlScaled', w1,
                'StockIdUsed', w2,
                'PouredByUserId', w0,
                'PouredOn', w3,
                'WorkOrderStatus', w2
            ]);
        }
    }
}