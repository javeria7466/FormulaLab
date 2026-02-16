import { DecimalEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface WorkOrderForm {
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

            var w0 = ServiceLookupEditor;
            var w1 = DecimalEditor;
            var w2 = LookupEditor;
            var w3 = StringEditor;

            initFormType(WorkOrderForm, [
                'RequestId', w0,
                'FormulaId', w0,
                'RequestedVolumeMl', w1,
                'AssignedToUserId', w2,
                'Status', w3
            ]);
        }
    }
}