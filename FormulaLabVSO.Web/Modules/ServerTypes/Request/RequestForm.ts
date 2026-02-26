import { DecimalEditor, EnumEditor, initFormType, PrefixedContext, StringEditor, TextAreaEditor } from "@serenity-is/corelib";
import { RequestStatus } from "../Modules/Request.Request.RequestStatus";

export interface RequestForm {
    CustomerName: StringEditor;
    InspirationName: StringEditor;
    InspirationLinks: TextAreaEditor;
    FinalApplication: StringEditor;
    TargetPricePoint: DecimalEditor;
    RequestedVolumeMl: DecimalEditor;
    NotesFromSales: TextAreaEditor;
    Status: EnumEditor;
}

export class RequestForm extends PrefixedContext {
    static readonly formKey = 'Request.Request';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!RequestForm.init) {
            RequestForm.init = true;

            var w0 = StringEditor;
            var w1 = TextAreaEditor;
            var w2 = DecimalEditor;
            var w3 = EnumEditor;

            initFormType(RequestForm, [
                'CustomerName', w0,
                'InspirationName', w0,
                'InspirationLinks', w1,
                'FinalApplication', w0,
                'TargetPricePoint', w2,
                'RequestedVolumeMl', w2,
                'NotesFromSales', w1,
                'Status', w3
            ]);
        }
    }
}

[RequestStatus]; // referenced types