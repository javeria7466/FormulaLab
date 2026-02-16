import { DecimalEditor, initFormType, LookupEditor, PrefixedContext, StringEditor, TextAreaEditor } from "@serenity-is/corelib";

export interface RequestForm {
    RequestId: StringEditor;
    CreatedByUserId: LookupEditor;
    CustomerName: StringEditor;
    InspirationName: StringEditor;
    InspirationLinks: TextAreaEditor;
    FinalApplication: StringEditor;
    TargetPricePoint: DecimalEditor;
    RequestedVolumeMl: DecimalEditor;
    NotesFromSales: TextAreaEditor;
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
            var w1 = LookupEditor;
            var w2 = TextAreaEditor;
            var w3 = DecimalEditor;

            initFormType(RequestForm, [
                'RequestId', w0,
                'CreatedByUserId', w1,
                'CustomerName', w0,
                'InspirationName', w0,
                'InspirationLinks', w2,
                'FinalApplication', w0,
                'TargetPricePoint', w3,
                'RequestedVolumeMl', w3,
                'NotesFromSales', w2,
                'Status', w0
            ]);
        }
    }
}