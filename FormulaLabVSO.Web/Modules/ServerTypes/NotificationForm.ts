import { DateEditor, initFormType, IntegerEditor, LookupEditor, PrefixedContext, StringEditor, TextAreaEditor } from "@serenity-is/corelib";

export interface NotificationForm {
    EventType: StringEditor;
    RequestId: IntegerEditor;
    ToUserId: LookupEditor;
    Channel: StringEditor;
    Status: StringEditor;
    Message: TextAreaEditor;
    SentOn: DateEditor;
}

export class NotificationForm extends PrefixedContext {
    static readonly formKey = 'Notification.Notification';
    private static init: boolean;

    constructor(prefix: string) {
        super(prefix);

        if (!NotificationForm.init) {
            NotificationForm.init = true;

            var w0 = StringEditor;
            var w1 = IntegerEditor;
            var w2 = LookupEditor;
            var w3 = TextAreaEditor;
            var w4 = DateEditor;

            initFormType(NotificationForm, [
                'EventType', w0,
                'RequestId', w1,
                'ToUserId', w2,
                'Channel', w0,
                'Status', w0,
                'Message', w3,
                'SentOn', w4
            ]);
        }
    }
}