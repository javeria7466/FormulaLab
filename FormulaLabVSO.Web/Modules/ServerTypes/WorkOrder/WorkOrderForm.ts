import { DecimalEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface WorkOrderForm {
    WorkOrderId: StringEditor;
    RequestId: ServiceLookupEditor;
    FormulaId: ServiceLookupEditor;
    RequestedVolumeMl: DecimalEditor;
    AssignedToUserId: LookupEditor;
    Status: StringEditor;
}

export class WorkOrderForm extends PrefixedContext {
    static readonly formKey = 'WorkOrder.WorkOrder';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!WorkOrderForm.init) {
            WorkOrderForm.init = true;

            var w0 = StringEditor;
            var w1 = ServiceLookupEditor;
            var w2 = DecimalEditor;
            var w3 = LookupEditor;

            initFormType(WorkOrderForm, [
                'WorkOrderId', w0,
                'RequestId', w1,
                'FormulaId', w1,
                'RequestedVolumeMl', w2,
                'AssignedToUserId', w3,
                'Status', w0
            ]);
        }
    }
}