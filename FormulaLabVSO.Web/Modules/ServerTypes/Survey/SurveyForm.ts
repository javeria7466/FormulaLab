import { DateEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor, TextAreaEditor } from "@serenity-is/corelib";

export interface SurveyForm {
    RequestId: ServiceLookupEditor;
    FormulaId: ServiceLookupEditor;
    SurveyUrlToken: StringEditor;
    NotesToDisclose: TextAreaEditor;
    Status: StringEditor;
    SentOn: DateEditor;
    CreatedByUserId: LookupEditor;
}

export class SurveyForm extends PrefixedContext {
    static readonly formKey = 'Survey.Survey';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!SurveyForm.init) {
            SurveyForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = StringEditor;
            var w2 = TextAreaEditor;
            var w3 = DateEditor;
            var w4 = LookupEditor;

            initFormType(SurveyForm, [
                'RequestId', w0,
                'FormulaId', w0,
                'SurveyUrlToken', w1,
                'NotesToDisclose', w2,
                'Status', w1,
                'SentOn', w3,
                'CreatedByUserId', w4
            ]);
        }
    }
}