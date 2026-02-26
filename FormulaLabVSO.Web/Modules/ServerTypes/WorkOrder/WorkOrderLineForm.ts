import { DateEditor, DecimalEditor, initFormType, IntegerEditor, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface WorkOrderLineForm {
    WorkOrderId: IntegerEditor;
    FormulaLineId: ServiceLookupEditor;
    IngredientCodeMapId: ServiceLookupEditor;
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

            var w0 = IntegerEditor;
            var w1 = ServiceLookupEditor;
            var w2 = DecimalEditor;
            var w3 = StringEditor;
            var w4 = LookupEditor;
            var w5 = DateEditor;

            initFormType(WorkOrderLineForm, [
                'WorkOrderId', w0,
                'FormulaLineId', w1,
                'IngredientCodeMapId', w1,
                'QtyMlScaled', w2,
                'StockIdUsed', w3,
                'PouredByUserId', w4,
                'PouredOn', w5,
                'WorkOrderStatus', w3
            ]);
        }
    }
}