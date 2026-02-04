import { DecimalEditor, initFormType, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface RequestForm {
    RequestGuid: StringEditor;
    RequestNo: StringEditor;
    CreatedByUserId: StringEditor;
    CustomerName: StringEditor;
    InspirationName: StringEditor;
    InspirationLinks: StringEditor;
    FinalApplication: StringEditor;
    TargetPricePoint: DecimalEditor;
    RequestedVolumeMl: DecimalEditor;
    NotesFromSales: StringEditor;
    Status: StringEditor;
}

export class RequestForm extends PrefixedContext {
    static readonly formKey = 'Request.Request';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!RequestForm.init) {
            RequestForm.init = true;

            var w0 = StringEditor;
            var w1 = DecimalEditor;

            initFormType(RequestForm, [
                'RequestGuid', w0,
                'RequestNo', w0,
                'CreatedByUserId', w0,
                'CustomerName', w0,
                'InspirationName', w0,
                'InspirationLinks', w0,
                'FinalApplication', w0,
                'TargetPricePoint', w1,
                'RequestedVolumeMl', w1,
                'NotesFromSales', w0,
                'Status', w0
            ]);
        }
    }
}