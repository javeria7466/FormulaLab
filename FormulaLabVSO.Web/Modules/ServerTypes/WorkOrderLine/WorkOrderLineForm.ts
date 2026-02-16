import { DateEditor, DecimalEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface WorkOrderLineForm {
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

            var w0 = ServiceLookupEditor;
            var w1 = DecimalEditor;
            var w2 = StringEditor;
            var w3 = LookupEditor;
            var w4 = DateEditor;

            initFormType(WorkOrderLineForm, [
                'WorkOrderId', w0,
                'FormulaLineId', w0,
                'IngredientCodeMapId', w0,
                'QtyMlScaled', w1,
                'StockIdUsed', w2,
                'PouredByUserId', w3,
                'PouredOn', w4,
                'WorkOrderStatus', w2
            ]);
        }
    }
}