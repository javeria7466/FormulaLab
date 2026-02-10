import { DateEditor, initFormType, LookupEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface SurveyForm {
    SurveyId: StringEditor;
    RequestId: ServiceLookupEditor;
    FormulaId: ServiceLookupEditor;
    SurveyUrlToken: StringEditor;
    NotesToDisclose: StringEditor;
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

            var w0 = StringEditor;
            var w1 = ServiceLookupEditor;
            var w2 = DateEditor;
            var w3 = LookupEditor;

            initFormType(SurveyForm, [
                'SurveyId', w0,
                'RequestId', w1,
                'FormulaId', w1,
                'SurveyUrlToken', w0,
                'NotesToDisclose', w0,
                'Status', w0,
                'SentOn', w2,
                'CreatedByUserId', w3
            ]);
        }
    }
}