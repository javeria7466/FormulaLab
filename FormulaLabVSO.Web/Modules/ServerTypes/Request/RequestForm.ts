import { DateEditor, DecimalEditor, initFormType, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface RequestForm {
    RequestId: StringEditor;
    RequestNo: StringEditor;
    CreatedByUserId: LookupEditor;
    CustomerName: StringEditor;
    InspirationName: StringEditor;
    InspirationLinks: StringEditor;
    FinalApplication: StringEditor;
    TargetPricePoint: DecimalEditor;
    RequestedVolumeMl: DecimalEditor;
    NotesFromSales: StringEditor;
    Status: StringEditor;
    CreatedOn: DateEditor;
    UpdatedOn: DateEditor;
}

export class RequestForm extends PrefixedContext {
    static readonly formKey = 'Request.Request';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!RequestForm.init) {
            RequestForm.init = true;

            var w0 = StringEditor;
            var w1 = LookupEditor;
            var w2 = DecimalEditor;
            var w3 = DateEditor;

            initFormType(RequestForm, [
                'RequestId', w0,
                'RequestNo', w0,
                'CreatedByUserId', w1,
                'CustomerName', w0,
                'InspirationName', w0,
                'InspirationLinks', w0,
                'FinalApplication', w0,
                'TargetPricePoint', w2,
                'RequestedVolumeMl', w2,
                'NotesFromSales', w0,
                'Status', w0,
                'CreatedOn', w3,
                'UpdatedOn', w3
            ]);
        }
    }
}