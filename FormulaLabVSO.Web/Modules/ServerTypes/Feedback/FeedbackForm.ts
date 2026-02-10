import { initFormType, IntegerEditor, PrefixedContext, ServiceLookupEditor, StringEditor } from "@serenity-is/corelib";

export interface FeedbackForm {
    FeedbackId: StringEditor;
    SurveyId: ServiceLookupEditor;
    RequestId: ServiceLookupEditor;
    SubmittedBy: StringEditor;
    FeedbackType: StringEditor;
    FeedbackText: StringEditor;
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

            var w0 = StringEditor;
            var w1 = ServiceLookupEditor;
            var w2 = IntegerEditor;

            initFormType(FeedbackForm, [
                'FeedbackId', w0,
                'SurveyId', w1,
                'RequestId', w1,
                'SubmittedBy', w0,
                'FeedbackType', w0,
                'FeedbackText', w0,
                'AudioUrl', w0,
                'Rating', w2
            ]);
        }
    }
}