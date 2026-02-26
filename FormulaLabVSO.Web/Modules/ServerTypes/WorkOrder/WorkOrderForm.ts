import { DecimalEditor, EnumEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor } from "@serenity-is/corelib";
import { WorkOrderStatus } from "../Modules/WorkOrder.WorkOrder.WorkOrderStatus";

export interface WorkOrderForm {
    RequestId: ServiceLookupEditor;
    FormulaId: ServiceLookupEditor;
    RequestedVolumeMl: DecimalEditor;
    AssignedToUserId: LookupEditor;
    Status: EnumEditor;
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
            var w3 = EnumEditor;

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

[WorkOrderStatus]; // referenced types