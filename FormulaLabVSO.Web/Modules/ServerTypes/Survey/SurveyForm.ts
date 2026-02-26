import { DateEditor, EnumEditor, initFormType, PrefixedContext, ServiceLookupEditor, TextAreaEditor } from "@serenity-is/corelib";
import { SurveyStatus } from "../Modules/Survey.Survey.SurveyStatus";

export interface SurveyForm {
    RequestId: ServiceLookupEditor;
    FormulaId: ServiceLookupEditor;
    NotesToDisclose: TextAreaEditor;
    Status: EnumEditor;
    SentOn: DateEditor;
}

export class SurveyForm extends PrefixedContext {
    static readonly formKey = 'Survey.Survey';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!SurveyForm.init) {
            SurveyForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = TextAreaEditor;
            var w2 = EnumEditor;
            var w3 = DateEditor;

            initFormType(SurveyForm, [
                'RequestId', w0,
                'FormulaId', w0,
                'NotesToDisclose', w1,
                'Status', w2,
                'SentOn', w3
            ]);
        }
    }
}

[SurveyStatus]; // referenced types