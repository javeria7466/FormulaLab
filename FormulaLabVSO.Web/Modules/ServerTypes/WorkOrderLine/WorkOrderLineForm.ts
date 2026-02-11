import { DateEditor, DecimalEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface WorkOrderLineForm {
    WorkOrderLineId: StringEditor;
    WorkOrderId: ServiceLookupEditor;
    FormulaLineId: ServiceLookupEditor;
    IngredientCodeMapId: ServiceLookupEditor;
    QtyMlScaled: DecimalEditor;
    StockIdUsed: StringEditor;
    PouredByUserId: LookupEditor;
    PouredOn: DateEditor;
    WorkOrderStatus: StringEditor;
}

export class WorkOrderLineForm extends PrefixedContext {
    static readonly formKey = 'WorkOrderLine.WorkOrderLine';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!WorkOrderLineForm.init) {
            WorkOrderLineForm.init = true;

            var w0 = StringEditor;
            var w1 = ServiceLookupEditor;
            var w2 = DecimalEditor;
            var w3 = LookupEditor;
            var w4 = DateEditor;

            initFormType(WorkOrderLineForm, [
                'WorkOrderLineId', w0,
                'WorkOrderId', w1,
                'FormulaLineId', w1,
                'IngredientCodeMapId', w1,
                'QtyMlScaled', w2,
                'StockIdUsed', w0,
                'PouredByUserId', w3,
                'PouredOn', w4,
                'WorkOrderStatus', w0
            ]);
        }
    }
}