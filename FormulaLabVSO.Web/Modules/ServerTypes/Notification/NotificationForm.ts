import { DateEditor, initFormType, IntegerEditor, LookupEditor, PrefixedContext, StringEditor } from "@serenity-is/corelib";

export interface NotificationForm {
    NotificationId: StringEditor;
    EventType: StringEditor;
    RequestId: IntegerEditor;
    ToUserId: LookupEditor;
    Channel: StringEditor;
    Message: StringEditor;
    Status: StringEditor;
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
            var w3 = DateEditor;

            initFormType(NotificationForm, [
                'NotificationId', w0,
                'EventType', w0,
                'RequestId', w1,
                'ToUserId', w2,
                'Channel', w0,
                'Message', w0,
                'Status', w0,
                'SentOn', w3
            ]);
        }
    }
}