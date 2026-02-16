import { initFormType, IntegerEditor, PrefixedContext, ServiceLookupEditor, StringEditor, TextAreaEditor } from "@serenity-is/corelib";

export interface FeedbackForm {
    SurveyId: ServiceLookupEditor;
    RequestId: ServiceLookupEditor;
    FeedbackType: StringEditor;
    FeedbackText: TextAreaEditor;
    AudioUrl: StringEditor;
    Rating: IntegerEditor;
}

export class FeedbackForm extends PrefixedContext {
    static readonly formKey = 'Feedback.Feedback';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!FeedbackForm.init) {
            FeedbackForm.init = true;

            var w0 = ServiceLookupEditor;
            var w1 = StringEditor;
            var w2 = TextAreaEditor;
            var w3 = IntegerEditor;

            initFormType(FeedbackForm, [
                'SurveyId', w0,
                'RequestId', w0,
                'FeedbackType', w1,
                'FeedbackText', w2,
                'AudioUrl', w1,
                'Rating', w3
            ]);
        }
    }
}